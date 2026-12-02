package com.example.cisuserapi;

import com.example.cisuserapi.repository.UserMongoRepository;
import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import static org.junit.jupiter.api.Assertions.assertTrue;

@SpringBootTest
class MongoDBConnectionTest {
    
    @Autowired(required = false)
    private UserMongoRepository repository;
    
    @Test
    @DisplayName("Conexión a MongoDB exitosa")
    void testMongoConnection() {
        assertTrue(repository != null, "Repositorio debe estar disponible");
        long count = repository.count();
        assertTrue(count >= 0, "Debe poder consultar MongoDB");
    }
}
