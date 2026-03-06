## API Projelerimizi Çalıştırma ve Test Etme

#### İlgili portlarda API projelerimizi çalıştıralım :

```bash
cd src/UserService/UserService.Api
dotnet run --urls http://localhost:5001

cd src/RoleService/RoleService.Api
dotnet run --urls http://localhost:5002
```

#### Sonrasında Swagger üzerinden testlerimizi yapalım :
```
UserService Swagger: http://localhost:5001/swagger
RoleService Swagger: http://localhost:5002/swagger
