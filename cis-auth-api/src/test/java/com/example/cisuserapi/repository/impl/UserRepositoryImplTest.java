package com.example.cisuserapi.repository.impl;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import jakarta.persistence.NoResultException;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import com.example.cisuserapi.entity.User;

@ExtendWith(MockitoExtension.class)
public class UserRepositoryImplTest {

    @Mock
    private EntityManager entityManager;

    @Mock
    private TypedQuery<User> query;

    @InjectMocks
    private UserRepositoryImpl repository;

    private User user;
    private String id = "123";

    @BeforeEach
    public void setUp() {
        user = User.builder()
            .id(id)
            .name("Luis")
            .login("test@test.com")
            .password("encoded_1234")
            .build();
    }

    @Test
    public void findByUsernameWhenUserExistsTest() {
        when(entityManager.createQuery(anyString(), eq(User.class))).thenReturn(query);
        when(query.setParameter(anyString(), any())).thenReturn(query);
        when(query.getSingleResult()).thenReturn(user);

        Optional<User> result = repository.findByUsername("test@test.com");

        assertTrue(result.isPresent());
        assertEquals("test@test.com", result.get().getLogin());
    }

    @Test
    public void findByUsernameWhenNotFoundReturnsEmptyTest() {
        when(entityManager.createQuery(anyString(), eq(User.class))).thenReturn(query);
        when(query.setParameter(anyString(), any())).thenReturn(query);
        when(query.getSingleResult()).thenThrow(new NoResultException());

        Optional<User> result = repository.findByUsername("unknown");

        assertTrue(result.isEmpty());
    }

    @Test
    public void findByLoginSuccessTest() {
        List<User> list = List.of(user);
        when(entityManager.createQuery(anyString(), eq(User.class))).thenReturn(query);
        when(query.setParameter(anyString(), any())).thenReturn(query);
        when(query.getResultList()).thenReturn(list);

        Optional<User> result = repository.findByLogin("test@test.com");

        assertTrue(result.isPresent());
        verify(query).setParameter("login", "test@test.com");
    }

    @Test
    public void saveUserWhenUserIsNewTest() {
        when(entityManager.find(User.class, id)).thenReturn(null);
        var result = repository.saveUser(user);
        assertNotNull(result);
        verify(entityManager).persist(user);
    }

    @Test
    public void deleteByIdWhenUserExistsTest() {
        when(entityManager.find(User.class, id)).thenReturn(user);
        var result = repository.deleteById(id);
        assertTrue(result);
        verify(entityManager).remove(user);
    }

@Test
    public void getAllUsersWithTwoUsersTest() {
        List<User> users = new ArrayList<>();
        users.add(user);

        User user2 = User.builder()
            .id("456")
            .name("Carlos")
            .login("c@test.com")
            .password("1111")
            .build();

        users.add(user2);

        when(entityManager.createQuery("FROM User", User.class)).thenReturn(query);
        when(query.getResultList()).thenReturn(users);
        
        var result = repository.getAllUsers();
        assertNotNull(result);
        assertEquals(2, result.size());
        verify(entityManager).createQuery("FROM User", User.class);
    }

    @Test
    public void getByIdWhenUserExistsTest() {
        when(entityManager.find(User.class, id)).thenReturn(user);

        var result = repository.getById(id);
        assertTrue(result.isPresent());
        assertEquals(id, result.get().getId());
        verify(entityManager).find(User.class, id);
    }

    @Test
    public void getByIdWhenUserDoesNotExistTest() {
        when(entityManager.find(User.class, id)).thenReturn(null);
        var result = repository.getById(id);
        assertTrue(result.isEmpty());
        verify(entityManager).find(User.class, id);
    }

    @Test
    public void saveUserWithNullUserTest() {

        Exception exception = assertThrows(
            IllegalArgumentException.class,
            () -> repository.saveUser(null)
        );
        assertEquals("USER MUST NOT BE NULL", exception.getMessage());
    }

    @Test
    public void deleteUserWithNullIdTest() {
        Exception exception = assertThrows(
            IllegalArgumentException.class,
            () -> repository.deleteById(null)
        );
        assertEquals("ID MUST NOT BE NULL", exception.getMessage());
    }

    @Test
    public void deleteByIdWhenUserDoesNotExistTest() {
        when(entityManager.find(User.class, id)).thenReturn(null);
        var result = repository.deleteById(id);
        assertFalse(result);
        verify(entityManager).find(User.class, id);
    }
}
