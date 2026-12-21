
# Support Ticket Management System — ER Diagram

```mermaid
erDiagram

    USER {
        uuid Id PK
        string FirstName
        string LastName
        string Email UK
        string PasswordHash
        string PhoneNumber "NULL"
        string ProfileImageUrl "NULL"
        string Role
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    CATEGORY {
        uuid Id PK
        string Name UK
        string Description "NULL"
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    TICKET {
        uuid Id PK
        string Title
        text Description
        uuid CustomerId FK
        uuid AssignedAgentId "FK, NULL"
        uuid CategoryId FK
        string Status
        string Priority
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    TICKET_REPLY {
        uuid Id PK
        uuid TicketId FK
        uuid SenderId FK
        text Message
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    ATTACHMENT {
        uuid Id PK
        uuid TicketId FK
        uuid TicketReplyId "FK, NULL"
        uuid UploadedById FK
        string FileName
        string FileUrl
        string ContentType
        bigint FileSize
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    TICKET_ASSIGNMENT {
        uuid Id PK
        uuid TicketId FK
        uuid AssignedAgentId FK
        uuid AssignedById FK
        string Status
        datetime AcceptedAt "NULL"
        datetime RejectedAt "NULL"
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    NOTIFICATION {
        uuid Id PK
        uuid UserId FK
        uuid TicketId "FK, NULL"
        string Type
        text Message
        bool IsRead
        datetime ReadAt "NULL"
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    TICKET_RATING {
        uuid Id PK
        uuid TicketId FK, UK
        uuid CustomerId FK
        int Rating
        string Feedback "NULL"
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    TICKET_HISTORY {
        uuid Id PK
        uuid TicketId FK
        uuid ChangedById FK
        string ChangeType
        string OldValue "NULL"
        string NewValue "NULL"
        string Description "NULL"
        datetime CreatedAt
        datetime UpdatedAt "NULL"
    }

    %% USER RELATIONSHIPS

    USER ||--o{ TICKET : "creates"
    USER o|--o{ TICKET : "assigned to"

    USER ||--o{ TICKET_REPLY : "sends"

    USER ||--o{ ATTACHMENT : "uploads"

    USER ||--o{ TICKET_ASSIGNMENT : "assigned as agent"
    USER ||--o{ TICKET_ASSIGNMENT : "assigns"

    USER ||--o{ NOTIFICATION : "receives"

    USER ||--o{ TICKET_RATING : "submits"

    USER ||--o{ TICKET_HISTORY : "changes"

    %% CATEGORY RELATIONSHIP

    CATEGORY ||--o{ TICKET : "categorizes"

    %% TICKET RELATIONSHIPS

    TICKET ||--o{ TICKET_REPLY : "contains"

    TICKET ||--o{ ATTACHMENT : "has attachments"

    TICKET_REPLY o|--o{ ATTACHMENT : "has attachments"

    TICKET ||--o{ TICKET_ASSIGNMENT : "has assignment history"

    TICKET o|--o{ NOTIFICATION : "generates"

    TICKET ||--o| TICKET_RATING : "receives"

    TICKET ||--o{ TICKET_HISTORY : "tracks changes"
```

