package com.example.cisuserapi.controllers;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.delete;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.security.test.web.servlet.request.SecurityMockMvcRequestPostProcessors.csrf;

import java.util.List;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest; 
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.test.context.support.WithMockUser;
import org.springframework.test.context.bean.override.mockito.MockitoBean; 
import org.springframework.test.web.servlet.MockMvc;

import com.example.cisuserapi.application.dto.UserCreateDto;
import com.example.cisuserapi.application.dto.UserResponseDto;
import com.example.cisuserapi.application.dto.UserUpdateDto;
import com.example.cisuserapi.application.services.UserService;
import com.example.cisuserapi.exceptions.ResourceNotFoundException;
import com.example.cisuserapi.service.JwtService;

import com.fasterxml.jackson.databind.ObjectMapper;

@WebMvcTest(UserController.class)
public class UserControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockitoBean
    private UserService userService;

    @MockitoBean
    private JwtService jwtService;

    @MockitoBean
    private UserDetailsService userDetailsService;

    private final ObjectMapper objectMapper = new ObjectMapper();

    @Test
    @WithMockUser
    public void getAllUsersTest() throws Exception {
        UserResponseDto user = UserResponseDto.builder()
            .id("1")
            .name("Luis")
            .login("test@test.com")
            .build();

        when(userService.getAllUsers()).thenReturn(List.of(user));
        mockMvc.perform(get("/api/users"))
            .andExpect(status().isOk());
    }

    @Test
    @WithMockUser
    public void getUserByIdTest() throws Exception {
        UserResponseDto user = UserResponseDto.builder()
            .id("1")
            .name("Luis")
            .login("test@test.com")
            .build();

        when(userService.getUserById("1")).thenReturn(user);
        mockMvc.perform(get("/api/users/1"))
            .andExpect(status().isOk());
    }

    @Test
    @WithMockUser
    public void createUserTest() throws Exception {
        var createDto = new UserCreateDto("Luis", "test@test.com", "1234");
        UserResponseDto response = UserResponseDto.builder()
            .id("1")
            .name("Luis")
            .login("test@test.com")
            .build();

        when(userService.addUser(createDto)).thenReturn(response);
        mockMvc.perform(
            post("/api/users")
            .with(csrf())
            .contentType("application/json")
            .content(objectMapper.writeValueAsString(createDto))
        )
        .andExpect(status().isOk());
    }

    @Test
    @WithMockUser
    public void updateUserTest() throws Exception {
        var updateDto = new UserUpdateDto("Carlos", "c@test.com", "123");
        UserResponseDto response = UserResponseDto.builder()
            .id("1")
            .name("Carlos")
            .login("c@test.com")
            .build();

        when(userService.updateUser("1", updateDto)).thenReturn(response);

        mockMvc.perform(
            put("/api/users/1")
            .with(csrf())
            .contentType("application/json")
            .content(objectMapper.writeValueAsString(updateDto))
        )
        .andExpect(status().isOk());
    }

    @Test
    @WithMockUser
    public void deleteUserTest() throws Exception {
        when(userService.deleteUser("1")).thenReturn(true);

        mockMvc.perform(
            delete("/api/users/1")
            .with(csrf()))
            .andExpect(status().isOk());
    }

    @Test
@WithMockUser
public void getUserByIdNotFound_ShouldReturn404() throws Exception {
    // Simulamos que el servicio lanza la excepción
    when(userService.getUserById("999"))
        .thenThrow(new ResourceNotFoundException("Usuario no existe"));

    mockMvc.perform(get("/api/users/999"))
        .andExpect(status().isNotFound())
        .andExpect(jsonPath("$.error").value("Resource not found")) // Verifica el ErrorResponseDto
        .andExpect(jsonPath("$.message").value("Usuario no existe"));
}
}
