package com.example.cisuserapi;

import com.example.cisuserapi.document.UserDocument;
import com.example.cisuserapi.document.UserRoleEmbedded;
import com.example.cisuserapi.repository.UserMongoRepository;
import org.junit.jupiter.api.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;
import java.util.UUID;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest
@TestMethodOrder(MethodOrderer.OrderAnnotation.class)
class UserDocumentCRUDTest {
    
    @Autowired
    private UserMongoRepository repository;
    
    private static String testId;
    
    @Test
    @Order(1)
    @DisplayName("CREATE - Insertar nuevo usuario")
    void testCreate() {
        testId = UUID.randomUUID().toString();
        
        UserDocument doc = UserDocument.builder()
            .id(testId)
            .name("Usuario Test CRUD")
            .login("test.crud@example.com")
            .password("password123")
            .createdAt(LocalDateTime.now())
            .updatedAt(LocalDateTime.now())
            .userRoles(List.of(
                UserRoleEmbedded.builder().name("ROLE_USER").build()
            ))
            .build();
        
        UserDocument saved = repository.save(doc);
        
        assertNotNull(saved);
        assertEquals(testId, saved.getId());
        assertEquals("Usuario Test CRUD", saved.getName());
        assertEquals(1, saved.getUserRoles().size());
        assertEquals("ROLE_USER", saved.getUserRoles().get(0).getName());
    }
    
    @Test
    @Order(2)
    @DisplayName("READ - Buscar por ID")
    void testReadById() {
        Optional<UserDocument> found = repository.findById(testId);
        
        assertTrue(found.isPresent());
        assertEquals("test.crud@example.com", found.get().getLogin());
    }
    
    @Test
    @Order(3)
    @DisplayName("READ - Buscar por login")
    void testReadByLogin() {
        Optional<UserDocument> found = repository.findByLogin("test.crud@example.com");
        
        assertTrue(found.isPresent());
        assertEquals(testId, found.get().getId());
    }
    
    @Test
    @Order(4)
    @DisplayName("READ - existsByLogin")
    void testExistsByLogin() {
        assertTrue(repository.existsByLogin("test.crud@example.com"));
        assertFalse(repository.existsByLogin("no.existe@example.com"));
    }
    
    @Test
    @Order(5)
    @DisplayName("UPDATE - Actualizar nombre")
    void testUpdate() {
        UserDocument doc = repository.findById(testId).get();
        doc.setName("Usuario Test CRUD ACTUALIZADO");
        doc.setUpdatedAt(LocalDateTime.now());
        
        UserDocument updated = repository.save(doc);
        
        assertEquals("Usuario Test CRUD ACTUALIZADO", updated.getName());
    }
    
    @Test
    @Order(6)
    @DisplayName("DELETE - Eliminar usuario")
    void testDelete() {
        repository.deleteById(testId);
        
        Optional<UserDocument> found = repository.findById(testId);
        assertTrue(found.isEmpty());
    }
    
    @Test
    @Order(7)
    @DisplayName("Validar eliminación completa")
    void testDeleteVerified() {
        assertFalse(repository.existsByLogin("test.crud@example.com"));
    }
}
