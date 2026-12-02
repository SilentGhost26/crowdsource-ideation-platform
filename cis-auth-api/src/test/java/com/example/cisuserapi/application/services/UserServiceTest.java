package com.example.cisuserapi.application.services;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyString;
import static org.mockito.Mockito.times;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.UUID;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.crypto.password.PasswordEncoder; // Necesario para el mock

import com.example.cisuserapi.application.dto.UserCreateDto;
import com.example.cisuserapi.application.dto.UserResponseDto;
import com.example.cisuserapi.application.dto.UserUpdateDto;
import com.example.cisuserapi.application.mapper.UserMapper;
import com.example.cisuserapi.entity.User;
import com.example.cisuserapi.entity.Role;
import com.example.cisuserapi.entity.RoleEnum;
import com.example.cisuserapi.exceptions.ResourceNotFoundException;
import com.example.cisuserapi.repository.UserRepository;
import com.example.cisuserapi.repository.RoleRepository;

@ExtendWith(MockitoExtension.class)
public class UserServiceTest {

    @Mock
    private UserRepository repository;
    
    @Mock
    private UserMapper mapper;
    @Mock
    private RoleRepository roleRepository;

    @Mock
    private PasswordEncoder passwordEncoder; // Task: Integrar PasswordEncoder en el test

    @InjectMocks
    private UserService userService;

    private String id1;
    private String id2;
    private User user1;
    private User user2;

    @BeforeEach
    public void setUp() {
        id1 = UUID.randomUUID().toString();
        id2 = UUID.randomUUID().toString();
        
        user1 = User.builder()
            .id(id1)
            .name("luis")
            .login("L@test.com")
            .password("1234") // Password original en texto plano
            .build();

        user2 = User.builder()
            .id(id2)
            .name("Leonardo")
            .login("P@test.com")
            .password("0987")
            .build();
    }

    @Test
    public void addUserWithValidDtoTest() {
        UserCreateDto createDto = UserCreateDto.builder()
            .name(user1.getName())
            .login(user1.getLogin())
            .password("1234")
            .build();
        
        UserResponseDto responseDto = UserResponseDto.builder()
            .id(id1)
            .name(user1.getName())
            .login(user1.getLogin())
            .build();

        // Configuración de mocks para el flujo de cifrado
        when(mapper.mapFromCreate(createDto)).thenReturn(user1);
        when(roleRepository.findByName(any())).thenReturn(Optional.of(Role.builder().id(1L).name(RoleEnum.ROLE_USER).build()));
        when(passwordEncoder.encode("1234")).thenReturn("encoded_1234"); // Simulamos cifrado
        when(repository.saveUser(user1)).thenReturn(user1);
        when(mapper.mapToResponse(user1)).thenReturn(responseDto);

        var result = userService.addUser(createDto);

        assertEquals(responseDto, result);
        verify(passwordEncoder).encode("1234"); // Verificamos que se llamó al cifrado
        verify(repository).saveUser(user1);
    }

    @Test
    public void updateUserWithValidDtoTest() {
        UserUpdateDto updateDto = UserUpdateDto.builder()
            .name("Carlos")
            .login("L@test.com")
            .password("1111")
            .build();

        User updatedUser = User.builder()
            .id(id1)
            .name("Carlos")
            .login("L@test.com")
            .password("encoded_1111")
            .build();
        
        UserResponseDto responseDto = UserResponseDto.builder()
            .id(id1)
            .name("Carlos")
            .login("L@test.com")
            .build();

        when(repository.getById(id1)).thenReturn(Optional.ofNullable(user1));
        when(passwordEncoder.encode("1111")).thenReturn("encoded_1111");
        when(repository.saveUser(user1)).thenReturn(updatedUser);
        when(mapper.mapToResponse(updatedUser)).thenReturn(responseDto);

        var result = userService.updateUser(id1, updateDto);

        assertEquals(responseDto, result);
        verify(passwordEncoder).encode("1111"); // Verificamos cifrado en actualización
        verify(repository).saveUser(user1);
    }

    @Test
    public void getByIdWithValidIdTest() {
        UserResponseDto responseDto = UserResponseDto.builder()
            .id(id1)
            .name(user1.getName())
            .login(user1.getLogin())
            .build();

        when(repository.getById(id1)).thenReturn(Optional.ofNullable(user1));
        when(mapper.mapToResponse(user1)).thenReturn(responseDto);
        
        var result = userService.getUserById(id1);
        
        assertNotNull(result);
        assertEquals(id1, result.getId());
        verify(repository).getById(id1);
    }

    @Test
    public void getAllUsersWithTwoUsersSavedTest() {
        List<User> users = new ArrayList<>();
        users.add(user1);
        users.add(user2);

        UserResponseDto responseDto1 = UserResponseDto.builder().name(user1.getName()).build();
        UserResponseDto responseDto2 = UserResponseDto.builder().name(user2.getName()).build();

        when(repository.getAllUsers()).thenReturn(users);
        when(mapper.mapToResponse(user1)).thenReturn(responseDto1);
        when(mapper.mapToResponse(user2)).thenReturn(responseDto2);

        var result = userService.getAllUsers();
        
        assertNotNull(result);
        assertEquals(2, result.size());
        verify(repository).getAllUsers();
        verify(mapper, times(2)).mapToResponse(any(User.class));
    }

    @Test
    public void deleteByIdWithValidId() {
        when(repository.deleteById(id1)).thenReturn(true);
        var result = userService.deleteUser(id1);
        assertTrue(result);
        verify(repository).deleteById(id1);
    }

    @Test
    public void addUserWithDtoNullTest() {
        UserResponseDto responseDto = userService.addUser(null);
        assertNull(responseDto);
    }

    @Test
    public void deleteUserWithDtoNullIdTest() {
        var result = userService.deleteUser(null);
        assertEquals(false, result);
    }

    @Test
    public void getUserByIdWhenUserNotFoundTest() {
        when(repository.getById(id1)).thenReturn(Optional.empty());

        Exception exception = assertThrows(
            ResourceNotFoundException.class,
            () -> userService.getUserById(id1)
        );
        assertEquals("Resource with ID: " + id1 + " not found", exception.getMessage());
    }

    @Test
    public void updateUserWhenUserNotFoundTest() {
        UserUpdateDto updateDto = UserUpdateDto.builder()
            .name("Carlos").login("test@test.com").password("1234").build();

        when(repository.getById(id1)).thenReturn(Optional.empty());

        assertThrows(ResourceNotFoundException.class, () -> userService.updateUser(id1, updateDto));
    }

    @Test
    public void updateUserWithNullDtoTest() {
        var result = userService.updateUser(id1, null);
        assertNull(result);
    }

    @Test
    public void getAllUsersWithEmptyListTest() {
        when(repository.getAllUsers()).thenReturn(new ArrayList<>());
        var result = userService.getAllUsers();
        assertNotNull(result);
        assertTrue(result.isEmpty());
    }

    @Test
    public void addUserWithComplexEmailReturnsAdminRoleTest() {
        UserCreateDto createDto = UserCreateDto.builder()
            .name("Jefe")
            .login("jefe@admin.encargado.com.ve")
            .password("pass")
            .build();

        User expectedUser = User.builder()
            .name("Jefe")
            .login("jefe@admin.encargado.com.ve")
            .password("pass")
            .build();

        UserResponseDto responseDto = UserResponseDto.builder()
            .name("Jefe")
            .login("jefe@admin.encargado.com.ve")
            .build();

        when(mapper.mapFromCreate(createDto)).thenReturn(expectedUser);
        when(passwordEncoder.encode("pass")).thenReturn("encoded_pass");
        when(roleRepository.findByName(RoleEnum.ROLE_ADMIN)).thenReturn(Optional.of(Role.builder().id(1L).name(RoleEnum.ROLE_ADMIN).build()));
        when(repository.saveUser(expectedUser)).thenReturn(expectedUser);
        when(mapper.mapToResponse(expectedUser)).thenReturn(responseDto);

        var result = userService.addUser(createDto);
        assertEquals(responseDto, result);
        verify(mapper).mapFromCreate(createDto);
        verify(passwordEncoder).encode("pass");
        verify(repository).saveUser(expectedUser);
        verify(roleRepository).findByName(RoleEnum.ROLE_ADMIN);
    }
}
