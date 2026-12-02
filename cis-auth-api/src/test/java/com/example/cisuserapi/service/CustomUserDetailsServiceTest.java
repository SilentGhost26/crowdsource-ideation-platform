package com.example.cisuserapi.service;

import com.example.cisuserapi.entity.User;
import com.example.cisuserapi.repository.UserRepository;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UsernameNotFoundException;

import java.util.Optional;
import java.util.Set;
import com.example.cisuserapi.entity.Role;
import com.example.cisuserapi.entity.RoleEnum;
import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
public class CustomUserDetailsServiceTest {

    @Mock
    private UserRepository userRepository;

    @InjectMocks
    private CustomUserDetailsService customUserDetailsService;

    @Test
    public void loadUserByUsernameReturnsCorrectDetailsTest() {
        User mockUser = User.builder()
                .login("admin")
                .password("hash")
                .roles(Set.of(Role.builder().name(RoleEnum.ROLE_USER).build()))
                .build();
        when(userRepository.findByLogin("admin")).thenReturn(Optional.of(mockUser));

        UserDetails result = customUserDetailsService.loadUserByUsername("admin");

        assertNotNull(result);
        assertTrue(result instanceof User, "Should return our custom User entity");
        assertEquals("admin", result.getUsername());
        assertEquals("hash", result.getPassword());
        assertTrue(result.getAuthorities().stream().anyMatch(a -> a.getAuthority().equals("ROLE_USER")));
        verify(userRepository).findByLogin("admin");
    }

    @Test
    public void loadUserByUsernameThrowsExceptionWhenNotFoundTest() {
        when(userRepository.findByLogin("invalid")).thenReturn(Optional.empty());

        assertThrows(UsernameNotFoundException.class, 
            () -> customUserDetailsService.loadUserByUsername("invalid"));
    }
}