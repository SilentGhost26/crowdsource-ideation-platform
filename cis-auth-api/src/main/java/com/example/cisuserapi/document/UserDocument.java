package com.example.cisuserapi.document;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import lombok.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Document(collection = "users")
@Data
@NoArgsConstructor
@AllArgsConstructor
@Builder
public class UserDocument {
    
    @Id
    private String id;
    
    @Field("name")
    private String name;
    
    @Field("login")
    private String login;
    
    @Field("password")
    private String password;
    
    @Field("createdAt")
    private LocalDateTime createdAt;
    
    @Field("updatedAt")
    private LocalDateTime updatedAt;
    
    @Field("deletedAt")
    private LocalDateTime deletedAt;
    
    @Field("userRoles")
    @Builder.Default
    private List<UserRoleEmbedded> userRoles = new ArrayList<>();
}
