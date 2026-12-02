package com.example.cisuserapi.document;

import lombok.*;
import org.springframework.data.mongodb.core.mapping.Field;

@Data
@NoArgsConstructor
@AllArgsConstructor
@Builder
public class UserRoleEmbedded {
    
    @Field("name")
    private String name;
}
