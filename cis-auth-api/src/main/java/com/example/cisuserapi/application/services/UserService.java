package com.example.cisuserapi.application.services;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Set;
import java.util.UUID;

import org.apache.logging.log4j.LogManager;
import org.apache.logging.log4j.Logger;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

import com.example.cisuserapi.application.dto.UserCreateDto;
import com.example.cisuserapi.application.dto.UserResponseDto;
import com.example.cisuserapi.application.dto.UserUpdateDto;
import com.example.cisuserapi.application.mapper.UserMapper;
import com.example.cisuserapi.document.UserDocument;
import com.example.cisuserapi.document.UserRoleEmbedded;
import com.example.cisuserapi.entity.Role;
import com.example.cisuserapi.entity.RoleEnum;
import com.example.cisuserapi.entity.User;
import com.example.cisuserapi.exceptions.BadRequestException;
import com.example.cisuserapi.exceptions.ResourceNotFoundException;
import com.example.cisuserapi.repository.RoleRepository;
import com.example.cisuserapi.repository.UserMongoRepository;
import com.example.cisuserapi.repository.UserRepository;

import jakarta.annotation.PostConstruct;

@Service
public class UserService {

    private final String EMAIL_PATTERN = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}(?:\\.[a-zA-Z]{2,})?$";

    @Autowired(required = false)
    private UserRepository userRepository;

    @Autowired(required = false)
    private UserMongoRepository mongoRepository;

    @Autowired
    private UserMapper mapper;

    @Autowired(required = false)
    private RoleRepository roleRepository;

    @Autowired
    private PasswordEncoder passwordEncoder;

    private static final Logger logger = LogManager.getLogger(UserService.class);

    @Value("${app.database:mongodb}")
    private String activeDatabase;

    @PostConstruct
    public void init() {
        logger.info("=== USER SERVICE INITIALIZED ===");
        logger.info("Active Database: " + activeDatabase);
        logger.info("UserRepository available: " + (userRepository != null));
        logger.info("MongoRepository available: " + (mongoRepository != null));
    }

    public String getActiveDatabase() {
        return activeDatabase;
    }


    public UserResponseDto addUser(UserCreateDto dto) {
        if ("mongodb".equals(activeDatabase)) {
            return addUserMongo(dto);
        } else {
            return addUserMysql(dto);
        }
    }

    private UserResponseDto addUserMongo(UserCreateDto dto) {
        if (dto == null) {
            logger.error("PROBLEM WHILE ADDING USER: USER NULL");
            return null;
        }

        if (mongoRepository.existsByLogin(dto.getLogin())) {
            throw new BadRequestException("The login email already exists");
        }

        if (!isValidEmail(dto.getLogin())) {
            throw new BadRequestException("invalid format of email");
        }

        RoleEnum roleEnum = determineRoleFromEmail(dto.getLogin());

        UserDocument doc = UserDocument.builder()
                .id(UUID.randomUUID().toString())
                .name(dto.getName())
                .login(dto.getLogin())
                .password(passwordEncoder.encode(dto.getPassword()))
                .createdAt(LocalDateTime.now())
                .updatedAt(LocalDateTime.now())
                .userRoles(List.of(new UserRoleEmbedded(roleEnum.name())))
                .build();

        UserDocument saved = mongoRepository.save(doc);
        return mapMongoToResponse(saved);
    }

    private UserResponseDto addUserMysql(UserCreateDto dto) {
        if (dto == null) {
            logger.error("PROBLEM WHILE ADDING USER: USER NULL");
            return null;
        }
        var user = mapper.mapFromCreate(dto);
        
        user.setPassword(passwordEncoder.encode(user.getPassword()));

        if (haveNullOrEmptyValues(user)) {
            throw new BadRequestException("Body doesn't have a correct format");
        }
        
        if (existEmail(user.getLogin())) {
            throw new BadRequestException("The login email already exists");
        }
        if (!isValidEmail(user.getLogin())) {
            throw new BadRequestException("invalid format of email");
        }

        RoleEnum roleEnum = determineRoleFromEmail(user.getLogin());
        Role rolEncontrado = roleRepository.findByName(roleEnum)
                .orElseThrow(() -> new RuntimeException("Role not found"));
        user.setRoles(Set.of(rolEncontrado));

        var retornableUser = userRepository.saveUser(user);
        return mapper.mapToResponse(retornableUser);
    }


    public UserResponseDto updateUser(String id, UserUpdateDto dto) {
        if ("mongodb".equals(activeDatabase)) {
            return updateUserMongo(id, dto);
        } else {
            return updateUserMysql(id, dto);
        }
    }

    private UserResponseDto updateUserMongo(String id, UserUpdateDto dto) {
        if (dto == null) {
            logger.error("ERROR WHILE UPDATING USER: DTO NULL");
            return null;
        }

        UserDocument user = mongoRepository.findById(id)
                .orElseThrow(() -> new ResourceNotFoundException("Resource with ID: " + id + " not found"));

        if (dto.getLogin() != null && !dto.getLogin().equals(user.getLogin())
                && mongoRepository.existsByLogin(dto.getLogin())) {
            throw new BadRequestException("The login email already exists");
        }

        if (dto.getName() != null) user.setName(dto.getName());
        if (dto.getLogin() != null) user.setLogin(dto.getLogin());
        if (dto.getPassword() != null) user.setPassword(passwordEncoder.encode(dto.getPassword()));
        user.setUpdatedAt(LocalDateTime.now());

        UserDocument saved = mongoRepository.save(user);
        return mapMongoToResponse(saved);
    }

    private UserResponseDto updateUserMysql(String id, UserUpdateDto dto) {
        if (dto == null) {
            logger.error("ERROR WHILE ADDING USER: USER NULL");
            return null;
        }
        User user = userRepository.getById(id)
                .orElseThrow(() -> new ResourceNotFoundException("Resource with ID: " + id + " not found"));

        if (existEmail(dto.getLogin()) && !dto.getLogin().equals(user.getLogin())) {
            throw new BadRequestException("The login email already exists");
        }

        user.setName(dto.getName());
        user.setLogin(dto.getLogin());
        
        user.setPassword(passwordEncoder.encode(dto.getPassword()));

        if (haveNullOrEmptyValues(user)) {
            throw new BadRequestException("Body doesn't have a correct format");
        }
        
        if (!isValidEmail(user.getLogin())) {
            throw new BadRequestException("invalid format of email");
        }
        var retornableUser = userRepository.saveUser(user);
        return mapper.mapToResponse(retornableUser);
    }


    public List<UserResponseDto> getAllUsers() {
        if ("mongodb".equals(activeDatabase)) {
            if (mongoRepository != null) {
                return mongoRepository.findAll().stream()
                        .map(this::mapMongoToResponse)
                        .toList();
            }
        } else {
            if (userRepository != null) {
                return userRepository.getAllUsers().stream()
                        .map(mapper::mapToResponse)
                        .toList();
            }
        }
        return List.of();
    }


    public UserResponseDto getUserById(String id) {
        if ("mongodb".equals(activeDatabase)) {
            if (mongoRepository != null) {
                UserDocument user = mongoRepository.findById(id)
                        .orElseThrow(() -> new ResourceNotFoundException("Resource with ID: " + id + " not found"));
                return mapMongoToResponse(user);
            }
        } else {
            if (userRepository != null) {
                User user = userRepository.getById(id)
                        .orElseThrow(() -> new ResourceNotFoundException("Resource with ID: " + id + " not found"));
                return mapper.mapToResponse(user);
            }
        }
        throw new ResourceNotFoundException("Resource with ID: " + id + " not found");
    }


    public boolean deleteUser(String id) {
        if (id == null) {
            logger.error("ERROR WHILE DELETING USER: USER ID NULL");
            return false;
        }
        if ("mongodb".equals(activeDatabase)) {
            if (mongoRepository != null && mongoRepository.existsById(id)) {
                mongoRepository.deleteById(id);
                return true;
            }
        } else {
            if (userRepository != null) {
                return userRepository.deleteById(id);
            }
        }
        return false;
    }


    private UserResponseDto mapMongoToResponse(UserDocument doc) {
        return UserResponseDto.builder()
                .id(doc.getId())
                .name(doc.getName())
                .login(doc.getLogin())
                .build();
    }

    private boolean haveNullOrEmptyValues(User user) {
        boolean name = user.getName() == null || user.getName().isEmpty();
        boolean login = user.getLogin() == null || user.getLogin().isEmpty();
        boolean password = user.getPassword() == null || user.getPassword().isEmpty();
        
        return name || login || password;
    }

    private boolean existEmail(String email) {
        if ("mongodb".equals(activeDatabase)) {
            return mongoRepository != null && mongoRepository.existsByLogin(email);
        } else {
            return userRepository != null && userRepository.findByLogin(email).isPresent();
        }
    }

    private boolean isValidEmail(String email) {
        return email.matches(EMAIL_PATTERN);
    }

    private RoleEnum determineRoleFromEmail(String email) {
        if (email == null || !email.contains("@")) {
            return RoleEnum.ROLE_USER;
        }
        String domain = email.substring(email.indexOf("@") + 1).toLowerCase();
        if (domain.contains("admin")) {
            return RoleEnum.ROLE_ADMIN;
        }
        if (domain.contains("auditor")) {
            return RoleEnum.ROLE_AUDITOR;
        }
        return RoleEnum.ROLE_USER;
    }
}
