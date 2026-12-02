package com.example.cisuserapi.repository;

import com.example.cisuserapi.document.UserDocument;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;
import java.util.Optional;
import java.util.List;

@Repository
public interface UserMongoRepository extends MongoRepository<UserDocument, String> {
    
    // CREATE - heredado: save(), saveAll()
    // READ
    Optional<UserDocument> findByLogin(String login);
    List<UserDocument> findByNameContaining(String name);
    boolean existsByLogin(String login);
    
    // UPDATE - heredado: save() con ID existente
    // DELETE - heredado: deleteById(), delete()
}