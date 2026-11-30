1. Right-click the API project → Manage User Secrets, then add:
   {
     "ConnectionStrings": { "Default": "Server=...;Database=MRS;User Id=...;Password=...;TrustServerCertificate=True;" },
     "Jwt": { "Key": "any random string of at least 32 characters" }
   }
2. Run: Update-Database
3. Run the API project.