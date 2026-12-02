package com.example.cisuserapi.repository.impl;

import com.example.cisuserapi.entity.User;
import com.example.cisuserapi.repository.UserRepository;
import com.example.cisuserapi.repository.impl.UserRepositoryImpl;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.orm.jpa.DataJpaTest;
import org.springframework.context.annotation.Import;
import org.springframework.test.context.ActiveProfiles;

import java.util.Optional;
import static org.junit.jupiter.api.Assertions.*;

@DataJpaTest // Configura una DB H2 automáticamente
@Import(UserRepositoryImpl.class) // Importamos tu implementación real
@ActiveProfiles("h2")
public class UserRepositoryIntegrationTest {

    @Autowired
    private UserRepository userRepository;

    @Test
    public void saveAndFindUserTest() {
        User user = User.builder()
            .name("Integration Test")
            .login("h2@test.com")
            .password("password")
            .build();

        User saved = userRepository.saveUser(user);
        assertNotNull(saved.getId());

        Optional<User> found = userRepository.findByLogin("h2@test.com");
        assertTrue(found.isPresent());
        assertEquals("Integration Test", found.get().getName());
    }
}