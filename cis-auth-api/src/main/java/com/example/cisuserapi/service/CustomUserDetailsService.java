package com.example.cisuserapi.service;

import com.example.cisuserapi.document.UserDocument;
import com.example.cisuserapi.entity.Role;
import com.example.cisuserapi.entity.RoleEnum;
import com.example.cisuserapi.entity.User;
import com.example.cisuserapi.repository.UserMongoRepository;
import com.example.cisuserapi.repository.UserRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.stereotype.Service;
import org.apache.logging.log4j.LogManager;
import org.apache.logging.log4j.Logger;

import java.util.Set;
import java.util.stream.Collectors;

@Service
public class CustomUserDetailsService implements UserDetailsService {

    @Autowired(required = false)
    private UserRepository userRepository;

    @Autowired(required = false)
    private UserMongoRepository mongoRepository;

    @Value("${app.database:mongodb}")
    private String activeDatabase;

    private static final Logger logger = LogManager.getLogger(CustomUserDetailsService.class);

    @Override
    public UserDetails loadUserByUsername(String username) throws UsernameNotFoundException {
        
        logger.info("=== loadUserByUsername llamado con: " + username);
        logger.info("=== activeDatabase: " + activeDatabase);
        
        if ("mongodb".equals(activeDatabase) && mongoRepository != null) {
            UserDocument doc = mongoRepository.findByLogin(username)
                    .orElseThrow(() -> new UsernameNotFoundException("User not found: " + username));
            return convertToUserWithRoles(doc);
        }

        if (userRepository != null) {
            return userRepository.findByLogin(username)
                    .orElseThrow(() -> new UsernameNotFoundException("User not found: " + username));
        }

        throw new UsernameNotFoundException("User not found: " + username);
    }

    private User convertToUserWithRoles(UserDocument doc) {
        Set<Role> roles = doc.getUserRoles().stream()
                .map(roleEmbedded -> {
                    RoleEnum roleEnum;
                    try {
                        roleEnum = RoleEnum.valueOf(roleEmbedded.getName());
                    } catch (IllegalArgumentException e) {
                        roleEnum = RoleEnum.ROLE_USER;
                    }
                    return Role.builder()
                            .name(roleEnum)
                            .build();
                })
                .collect(Collectors.toSet());

        return User.builder()
                .id(doc.getId())
                .name(doc.getName())
                .login(doc.getLogin())
                .password(doc.getPassword())
                .roles(roles)
                .build();
    }
}
