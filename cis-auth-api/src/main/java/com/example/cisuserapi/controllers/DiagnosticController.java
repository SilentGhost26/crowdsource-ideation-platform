package com.example.cisuserapi.controllers;

import com.example.cisuserapi.application.services.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import java.util.HashMap;
import java.util.Map;

@RestController
@RequestMapping("/api/diagnostic")
public class DiagnosticController {

    @Autowired(required = false)
    private UserService userService;

    @Value("${app.database:unknown}")
    private String activeDatabase;

    @GetMapping("/db-status")
    public Map<String, String> getDatabaseStatus() {
        Map<String, String> status = new HashMap<>();
        status.put("activeDatabase", activeDatabase);
        if (userService != null) {
            status.put("userServiceActive", "true");
        }
        return status;
    }
}
