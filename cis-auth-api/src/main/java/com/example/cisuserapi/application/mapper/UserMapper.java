package com.example.cisuserapi.application.mapper;

import org.springframework.stereotype.Service;

import com.example.cisuserapi.application.dto.UserCreateDto;
import com.example.cisuserapi.application.dto.UserResponseDto;
import com.example.cisuserapi.application.dto.UserUpdateDto;
import com.example.cisuserapi.entity.User;

@Service
public class UserMapper {
    public UserResponseDto mapToResponse(User user) {

        return UserResponseDto.builder()
        .id(user.getId())
        .name(user.getName())
        .login(user.getLogin())
        .build();
    }

    public User mapFromCreate(UserCreateDto dto) {
        return User.builder()
        .name(dto.getName())
        .login(dto.getLogin())
        .password(dto.getPassword())
        .build();
    }

    public User mapFromUpdate(UserUpdateDto dto) {
        return User.builder()
        .name(dto.getName())
        .login(dto.getLogin())
        .password(dto.getPassword())
        .build();
    }
}
