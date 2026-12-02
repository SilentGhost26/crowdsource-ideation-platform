package com.example.cisuserapi.controllers;

import org.springframework.web.bind.annotation.RestController;

import com.example.cisuserapi.application.dto.UserCreateDto;
import com.example.cisuserapi.application.dto.UserResponseDto;
import com.example.cisuserapi.application.dto.UserUpdateDto;
import com.example.cisuserapi.application.services.UserService;

import java.util.List;

import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.security.access.prepost.PreAuthorize;

@RestController
@RequestMapping("/api/users")
public class UserController {
    private UserService userService;

    public UserController(UserService userService) {
        this.userService = userService;
    }

    @PreAuthorize("hasAnyRole('ADMIN', 'AUDITOR')")
    @GetMapping()
    public List<UserResponseDto> getAllUsers() {
        return userService.getAllUsers();
    }

    @PreAuthorize("hasAnyRole('ADMIN', 'AUDITOR') or authentication.principal.id == #id")
    @GetMapping("/{id}")
    public UserResponseDto getById(@PathVariable("id") String id) {
        return userService.getUserById(id);
    }

    @PreAuthorize("hasAnyRole('ADMIN')")
    @PostMapping()
    public UserResponseDto saveUser(@RequestBody UserCreateDto user) {
        return userService.addUser(user);
    }

    @PreAuthorize("hasAnyRole('ADMIN') or authentication.principal.id == #id")
    @PutMapping("/{id}")
    public UserResponseDto updateUser(@PathVariable String id, @RequestBody UserUpdateDto user) {
        return userService.updateUser(id, user);
    }

    @PreAuthorize("hasAnyRole('ADMIN') or authentication.principal.id == #id")
    @DeleteMapping("/{id}")
    public boolean deleteUser(@PathVariable String id) {
        return userService.deleteUser(id);
    }
}
