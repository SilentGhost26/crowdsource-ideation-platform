package com.example.cisuserapi.application.dto;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Getter;

@Getter
@AllArgsConstructor
@Builder
public class UserUpdateDto {
    private String name;
    private String login;
    private String password;
}
