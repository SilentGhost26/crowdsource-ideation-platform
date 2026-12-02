package com.example.cisuserapi.repository.impl;

import java.util.List;
import java.util.Optional;

import org.springframework.context.annotation.Profile;
import org.springframework.stereotype.Repository;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.Assert;

import com.example.cisuserapi.entity.User;
import com.example.cisuserapi.repository.UserRepository;

import jakarta.persistence.EntityManager;
import jakarta.persistence.NoResultException;
import jakarta.persistence.PersistenceContext;
import jakarta.persistence.TypedQuery;

@Profile({"local", "h2"})
@Repository
public class UserRepositoryImpl implements UserRepository {

    @PersistenceContext
    private EntityManager entityManager;

    // --- NUEVO MÉTODO IMPLEMENTADO ---
   @Override
    public Optional<User> findByUsername(String username) {
        Assert.notNull(username, "USERNAME MUST NOT BE NULL");
        
        // Cambiamos 'u.username' por 'u.login' para que coincida con tu entidad User
        // Y nos aseguramos de que el segundo parámetro sea User.class
        TypedQuery<User> query = entityManager.createQuery(
            "SELECT u FROM User u WHERE u.login = :username", User.class);
        query.setParameter("username", username);
        
        try {
            return Optional.of(query.getSingleResult());
        } catch (NoResultException e) {
            return Optional.empty();
        }
    }

    @Override
    @Transactional
    public User saveUser(User user) {
        Assert.notNull(user, "USER MUST NOT BE NULL");
        if (isNew(user)) {
            entityManager.persist(user);
            return user;
        } else {
            return entityManager.merge(user);
        }
    }

    @Override
    @Transactional
    public boolean deleteById(String id) {
        Assert.notNull(id, "ID MUST NOT BE NULL");
        
        var user = entityManager.find(User.class, id);
            
        if (user == null) {
            return false;
        }
        entityManager.remove(user);
        return true;
    }

    @Override
    public List<User> getAllUsers() {
        var query = entityManager.createQuery("FROM User", User.class);
        return query.getResultList();
    }

    @Override
    public Optional<User> getById(String id) {
        return Optional.ofNullable(entityManager.find(User.class, id));
    }

    @Override
    public Optional<User> findByLogin(String login) {
        var query = entityManager.createQuery(
            "FROM User u WHERE u.login = :login", User.class);
        query.setParameter("login", login);
        return query.getResultList().stream().findFirst();
    }

    private boolean isNew(User user) {
        if (user.getId() != null) {
            return this.entityManager.find(User.class, user.getId()) == null;
        } else {
            return true;
        }
    }
}
