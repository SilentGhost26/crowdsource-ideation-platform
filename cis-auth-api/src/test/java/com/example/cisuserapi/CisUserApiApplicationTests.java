package com.example.cisuserapi;

import org.junit.jupiter.api.Test;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.TestPropertySource;

@SpringBootTest
@TestPropertySource(properties = {
    "application.security.jwt.secret-key=404d6351665468576d5a7134743777217a25432a462d4a614e645267556b586e",
    "application.security.jwt.expiration=86400000",
    "application.security.jwt.refresh-token.expiration=604800000",
    "spring.datasource.url=jdbc:h2:mem:testdb;MODE=MySQL;DATABASE_TO_LOWER=TRUE",
    "spring.datasource.driver-class-name=org.h2.Driver",
    "spring.datasource.username=sa",
    "spring.datasource.password=",
    "spring.jpa.hibernate.ddl-auto=create-drop",
    "spring.dotenv.enabled=false",
    "spring.main.allow-bean-definition-overriding=true"
})
class CisUserApiApplicationTests {
    @Test
    void contextLoads() {
    }
}