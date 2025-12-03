# Multi-Tenant License Management System (Gov2Biz Assignment)
 
This project is a microservices-based system to manage professional licenses across multiple government agencies.
 
---
 
## Architecture
 
The solution contains the following microservices:
 
- **LicenseService.Api** – Handles license CRUD and business logic
- **DocumentService.Api** – Handles document upload for licenses
- **NotificationService.Api** – Sends notifications (simulated)
- **ApiGateway** – Central entry point using YARP reverse proxy
- **FrontEndMVC** – ASP.NET MVC client application (basic UI)
- **Shared** – Common models and interfaces
 
---
 
## Local Setup
 
### 1. Database
 
Update `appsettings.json` connection strings:
 
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=YOUR_SQL_SERVER;Initial Catalog=ASPREV_Dev;User ID=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
}

## Aws Deployment

Deployment will be performed using AWS ECS (Fargate).
Each microservice will be packaged as a Docker image and pushed to AWS ECR.
ECS Task Definitions will be created for License, Document, Notification, and API Gateway services.
An Application Load Balancer will forward traffic to the API Gateway container.
Sensitive settings like JWT secret and database connection strings will be stored in AWS Secrets Manager.
Logs and metrics will be collected using AWS CloudWatch.
This ensures scalable, secure, container-based deployment in the AWS cloud.