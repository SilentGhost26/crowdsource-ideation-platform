package com.example.cisuserapi.config;

import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Profile;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

@Configuration
@Profile("mongodb")
@ConditionalOnProperty(name = "app.database", havingValue = "mongodb")
@EnableMongoRepositories(basePackages = "com.example.cisuserapi.repository")
public class MongoConfig {
    
}
