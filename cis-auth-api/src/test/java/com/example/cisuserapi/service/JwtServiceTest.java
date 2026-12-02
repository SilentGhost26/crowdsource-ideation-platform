package com.example.cisuserapi.service;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.core.userdetails.User;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.test.util.ReflectionTestUtils;

import java.util.Collections;
import java.util.List;
import java.util.Set;

import io.jsonwebtoken.Claims;
import io.jsonwebtoken.Jwts;
import io.jsonwebtoken.security.Keys;
import com.example.cisuserapi.entity.Role;
import com.example.cisuserapi.entity.RoleEnum;

import static org.junit.jupiter.api.Assertions.*;

@ExtendWith(MockitoExtension.class)
public class JwtServiceTest {

    private JwtService jwtService;

    // Llave de prueba de 256 bits necesaria para SignatureAlgorithm.HS256
    private static final String SECRET_KEY = "404d6351665468576d5a7134743777217a25432a462d4a614e645267556b586e";
    private static final long EXPIRATION = 86400000L; // 24 horas

    private UserDetails userDetails;

    @BeforeEach
    public void setUp() {
        jwtService = new JwtService();
        
        // Inyectamos las propiedades que normalmente vienen del application.properties
        ReflectionTestUtils.setField(jwtService, "secretKey", SECRET_KEY);
        ReflectionTestUtils.setField(jwtService, "jwtExpiration", EXPIRATION);

        userDetails = User.builder()
            .username("testuser")
            .password("password")
            .authorities(Collections.emptyList())
            .build();
    }

    @Test
    public void generateTokenReturnsNonNullTokenTest() {
        String token = jwtService.generateToken(userDetails);
        
        assertNotNull(token);
        assertFalse(token.isEmpty());
    }

    @Test
    public void extractUsernameReturnsCorrectUsernameTest() {
        String token = jwtService.generateToken(userDetails);
        String username = jwtService.extractUsername(token);
        
        assertEquals("testuser", username);
    }

    @Test
    public void isTokenValidReturnsTrueForValidTokenTest() {
        String token = jwtService.generateToken(userDetails);
        
        assertTrue(jwtService.isTokenValid(token, userDetails));
    }

    @Test
    public void isTokenValidReturnsFalseForWrongUserTest() {
        String token = jwtService.generateToken(userDetails);

        UserDetails otherUser = User.builder()
            .username("otheruser")
            .password("password")
            .authorities(Collections.emptyList())
            .build();

        // El token es válido pero no pertenece al usuario que intenta usarlo
        assertFalse(jwtService.isTokenValid(token, otherUser));
    }

    @Test
    public void isTokenValidReturnsFalseForExpiredTokenTest() {
        // Configuramos una expiración negativa para forzar la expiración inmediata
        ReflectionTestUtils.setField(jwtService, "jwtExpiration", -1000L);
        String expiredToken = jwtService.generateToken(userDetails);
        
        // La librería JJWT lanzará una excepción al intentar parsear un token expirado
        assertThrows(Exception.class, () -> jwtService.isTokenValid(expiredToken, userDetails));
    }
    @Test
    public void generateTokenIncludesCustomClaimsTest() {
        Role role = new Role(1L, RoleEnum.ROLE_ADMIN);
        com.example.cisuserapi.entity.User customUser = com.example.cisuserapi.entity.User.builder()
                .id("1234")
                .login("admin")
                .password("pass")
                .roles(Set.of(role))
                .build();

        String token = jwtService.generateToken(customUser);
        
        Claims claims = Jwts.parserBuilder()
                .setSigningKey(Keys.hmacShaKeyFor(SECRET_KEY.getBytes()))
                .build()
                .parseClaimsJws(token)
                .getBody();

        assertEquals("1234", claims.get("id", String.class));
        List<String> extractedRoles = claims.get("roles", List.class);
        assertTrue(extractedRoles.contains("ROLE_ADMIN"));
    }

    @Test
    public void extractUsernameFromMalformedTokenThrowsExceptionTest() {
        String malformedToken = "not.a.valid.token";
        
        assertThrows(Exception.class, () -> jwtService.extractUsername(malformedToken));
    }
}
