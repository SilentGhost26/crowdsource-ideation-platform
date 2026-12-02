package com.example.cisuserapi.controllers;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
public class TestController {
    @GetMapping("/ping")
    public String ping(){
        return "API is alive and connection with DB MySQL ";
    }
}
