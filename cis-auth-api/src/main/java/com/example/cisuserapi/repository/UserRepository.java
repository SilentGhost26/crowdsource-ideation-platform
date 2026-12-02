package com.example.cisuserapi.repository;

import java.util.List;
import java.util.Optional;

import org.springframework.stereotype.Repository;

import com.example.cisuserapi.entity.User;

@Repository
public interface UserRepository {
    /**
     * Save or update an user in the persistence system
     * @param user : User that will be saved/updated
     * @return : User after to be saved/updated
     */
    public User saveUser(User user);

    /**
     * Delete an user in the persistence system
     * @param id : User's id of the user that will be deleted
     * @return : Boolean that indicate if the user was deleted
     */
    public boolean deleteById(String id);

    /**
     * Get all users from the persistence system
     * @return : A list that contains all users
     */
    public List<User> getAllUsers();

    /**
     * Get a user from the persistence system based on its id
     * @param id : User's id of the user that will be get
     * @return : The registry related with the id
     */
    public Optional<User> getById(String id);

    public Optional<User> findByUsername(String username);
    /**
     * Get a user from the persistence system based on its login
     * @param login : Login of the user that will be get
     * @return : The registry related with the login
     */
    public Optional<User> findByLogin(String login);
    
}
