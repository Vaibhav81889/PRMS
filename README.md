# CareLedger- Secure Patient Records and Billing

![CI](https://github.com/Vaibhav81889/PRMS/actions/workflows/ci.yml/badge.svg)

A web application for managing hospital patient records, doctors, appointments, and billing. Built as an IGNOU MCA project (MCSP-232) and extended with Docker and a CI pipeline.

## Features

- Role-based login (Admin, Doctor, Employee, Patient)
- Patient and doctor registration
- Appointment booking linked to patients and doctors
- Itemized billing (consultation, tests, medicine, room) with discount and tax
- Payment recording for pending bills
- Health endpoint at `/health`
- Application logging with `ILogger`
- BCrypt password hashing

## Tech Stack

| Layer | Technology |
|---|---|
| Web app | ASP.NET Core 8 (Razor Pages), C# |
| Database | MySQL 8.0 |
| Data access | MySql.Data (parameterized queries) |
| Tests | xUnit |
| Containers | Docker, Docker Compose |
| CI/CD | GitHub Actions, GitHub Container Registry |

## Run with Docker

Requirements: Docker Desktop.

```bash
copy .env.example .env      # Windows (use cp on Linux/macOS)
# edit .env and set MYSQL_ROOT_PASSWORD
docker compose up --build
```

The app runs at `http://localhost:8080/Login`. MySQL is exposed on port `3307`.

`db/init.sql` creates the schema only. Create the first admin user:

```bash
docker compose exec db mysql -uroot -p prms -e "INSERT INTO tblUser (username, password_hash, role, is_active) VALUES ('admin', 'admin123', 'admin', TRUE);"
```

Enter the password from your `.env` when prompted. Then log in with `admin` / `admin123`.

Stop and remove everything, including the database volume:

```bash
docker compose down -v
```

## Configuration

| Variable | Purpose |
|---|---|
| `MYSQL_ROOT_PASSWORD` | MySQL root password (set in `.env`) |
| `ConnectionStrings__PRMSConnection` | Connection string, set by `docker-compose.yml` |
| `ASPNETCORE_ENVIRONMENT` | `Docker` inside the container (disables HTTPS redirect) |

Secrets are read from environment variables. `.env` is excluded from Git.

## CI/CD

`.github/workflows/ci.yml` runs on every push:

1. **build-and-test:** restores, builds, and runs the xUnit tests.
2. **docker:** builds the Docker image. On `main`, it pushes the image to `ghcr.io` with the `latest` and commit SHA tags.

## Database

12 tables, normalized to 3NF: `tblUser`, `tblPatient`, `tblDoctor`, `tblEmployee`, `tblSpecialization`, `tblRoom`, `tblAppointment`, `tblMedicalRecord`, `tblAdmission`, `tblDischarge`, `tblBilling`, `tblBillingItem`.

```mermaid
erDiagram
    tblUser ||--o| tblPatient : "login"
    tblUser ||--o| tblDoctor : "login"
    tblUser ||--o| tblEmployee : "login"
    tblPatient ||--o{ tblAppointment : "books"
    tblDoctor ||--o{ tblAppointment : "attends"
    tblPatient ||--o{ tblMedicalRecord : "has"
    tblDoctor ||--o{ tblMedicalRecord : "writes"
    tblAppointment ||--o| tblMedicalRecord : "visit"
    tblPatient ||--o{ tblAdmission : "admitted"
    tblDoctor ||--o{ tblAdmission : "treats"
    tblRoom ||--o{ tblAdmission : "assigned"
    tblAdmission ||--o| tblDischarge : "ends"
    tblPatient ||--o{ tblBilling : "billed"
    tblAppointment ||--o| tblBilling : "OPD bill"
    tblAdmission ||--o| tblBilling : "IPD bill"
    tblBilling ||--o{ tblBillingItem : "contains"
```

## Screenshots

| Login | Admin dashboard |
|---|---|
| ![Login](docs/screenshots/login.png) | ![Dashboard](docs/screenshots/dashboard.png) |

| Patient list | Pay bills |
|---|---|
| ![Patients](docs/screenshots/patients.png) | ![Pay bills](docs/screenshots/paybill.png) |

## Known Limitations

- Passwords are hashed with BCrypt. Seed passwords inserted as plain text are upgraded to hashes on first login.
- Payments are recorded in the database. No payment gateway is integrated yet.
- Doctor, Employee, and Patient dashboards have limited features compared to Admin.

## Project Structure

```
Pages/           Razor Pages (UI and page logic)
PRMS.Tests/      xUnit tests for billing calculation
db/init.sql      Database schema
Dockerfile       Multi-stage build
docker-compose.yml
.github/workflows/ci.yml
```
