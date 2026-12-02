package com.example.cisuserapi.config;

import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Profile;
import org.springframework.data.jpa.repository.config.EnableJpaRepositories;

@Configuration
@Profile("local")
@ConditionalOnProperty(name = "app.database", havingValue = "mysql")
@EnableJpaRepositories(basePackages = "com.example.cisuserapi.repository")
public class JpaConfig {
}
