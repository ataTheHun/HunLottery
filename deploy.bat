@echo off
REM HunLottery Deployment Script for Windows
REM This script helps deploy the application to various cloud platforms

echo 🎲 HunLottery Deployment Script
echo ================================

REM Check if Docker is installed
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker is not installed. Please install Docker Desktop first.
    exit /b 1
)

REM Check if Docker Compose is installed
docker-compose --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker Compose is not installed. Please install Docker Compose first.
    exit /b 1
)

if "%1"=="local" goto deploy_local
if "%1"=="azure" goto deploy_azure
if "%1"=="aws" goto deploy_aws
if "%1"=="help" goto show_help
if "%1"=="-h" goto show_help
if "%1"=="--help" goto show_help
if "%1"=="" goto deploy_local

echo ❌ Unknown option: %1
goto show_help

:deploy_local
echo 🚀 Deploying locally with Docker Compose...

REM Stop existing containers
docker-compose down 2>nul

REM Build and start services
docker-compose up --build -d

echo ✅ Application deployed locally!
echo 🌐 Access the application at: http://localhost:5000
echo 📊 Database available at: localhost:5432
echo.
echo To view logs: docker-compose logs -f
echo To stop: docker-compose down
goto end

:deploy_azure
echo ☁️  Deploying to Azure...
echo.
echo ❌ Azure deployment requires manual setup.
echo Please follow the README.md instructions for Azure deployment.
echo.
echo Steps:
echo 1. Install Azure CLI
echo 2. Login with: az login
echo 3. Create resource group
echo 4. Create container registry
echo 5. Build and push image
echo 6. Create PostgreSQL database
echo 7. Create App Service
echo 8. Configure connection string
goto end

:deploy_aws
echo ☁️  Deploying to AWS...
echo.
echo ❌ AWS deployment requires manual setup.
echo Please follow the README.md instructions for AWS deployment.
echo.
echo Steps:
echo 1. Install AWS CLI
echo 2. Configure credentials
echo 3. Create ECS cluster
echo 4. Push image to ECR
echo 5. Create RDS PostgreSQL
echo 6. Create ECS service
goto end

:show_help
echo Usage: %0 [OPTION]
echo.
echo Options:
echo   local    Deploy locally with Docker Compose
echo   azure    Deploy to Azure (requires Azure CLI)
echo   aws      Deploy to AWS (requires AWS CLI)
echo   help     Show this help message
echo.
echo Examples:
echo   %0 local
echo   %0 azure
echo   %0 aws
goto end

:end
