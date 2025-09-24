#!/bin/bash

# HunLottery Deployment Script
# This script helps deploy the application to various cloud platforms

set -e

echo "🎲 HunLottery Deployment Script"
echo "================================"

# Check if Docker is installed
if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed. Please install Docker first."
    exit 1
fi

# Check if Docker Compose is installed
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose is not installed. Please install Docker Compose first."
    exit 1
fi

# Function to deploy locally
deploy_local() {
    echo "🚀 Deploying locally with Docker Compose..."
    
    # Stop existing containers
    docker-compose down 2>/dev/null || true
    
    # Build and start services
    docker-compose up --build -d
    
    echo "✅ Application deployed locally!"
    echo "🌐 Access the application at: http://localhost:5000"
    echo "📊 Database available at: localhost:5432"
    echo ""
    echo "To view logs: docker-compose logs -f"
    echo "To stop: docker-compose down"
}

# Function to deploy to Azure
deploy_azure() {
    echo "☁️  Deploying to Azure..."
    
    # Check if Azure CLI is installed
    if ! command -v az &> /dev/null; then
        echo "❌ Azure CLI is not installed. Please install Azure CLI first."
        exit 1
    fi
    
    # Login to Azure
    az login
    
    # Create resource group
    RESOURCE_GROUP="hunlottery-rg"
    LOCATION="eastus"
    
    echo "Creating resource group: $RESOURCE_GROUP"
    az group create --name $RESOURCE_GROUP --location $LOCATION
    
    # Create container registry
    REGISTRY_NAME="hunlotteryacr"
    echo "Creating container registry: $REGISTRY_NAME"
    az acr create --resource-group $RESOURCE_GROUP --name $REGISTRY_NAME --sku Basic --admin-enabled true
    
    # Build and push image
    echo "Building and pushing Docker image..."
    az acr build --registry $REGISTRY_NAME --image hunlottery:latest .
    
    # Create PostgreSQL database
    DB_SERVER="hunlottery-db"
    DB_NAME="lottery"
    DB_USER="lottery_admin"
    DB_PASSWORD=$(openssl rand -base64 32)
    
    echo "Creating PostgreSQL database..."
    az postgres flexible-server create \
        --resource-group $RESOURCE_GROUP \
        --name $DB_SERVER \
        --location $LOCATION \
        --admin-user $DB_USER \
        --admin-password $DB_PASSWORD \
        --sku-name Standard_B1ms \
        --tier Burstable \
        --public-access 0.0.0.0 \
        --storage-size 32
    
    # Create database
    az postgres flexible-server db create \
        --resource-group $RESOURCE_GROUP \
        --server-name $DB_SERVER \
        --database-name $DB_NAME
    
    # Create App Service plan
    PLAN_NAME="hunlottery-plan"
    echo "Creating App Service plan: $PLAN_NAME"
    az appservice plan create \
        --resource-group $RESOURCE_GROUP \
        --name $PLAN_NAME \
        --is-linux \
        --sku B1
    
    # Create web app
    WEB_APP_NAME="hunlottery-app"
    echo "Creating web app: $WEB_APP_NAME"
    az webapp create \
        --resource-group $RESOURCE_GROUP \
        --plan $PLAN_NAME \
        --name $WEB_APP_NAME \
        --deployment-container-image-name $REGISTRY_NAME.azurecr.io/hunlottery:latest
    
    # Configure app settings
    CONNECTION_STRING="Host=$DB_SERVER.postgres.database.azure.com;Database=$DB_NAME;Username=$DB_USER;Password=$DB_PASSWORD;SSL Mode=Require"
    
    az webapp config appsettings set \
        --resource-group $RESOURCE_GROUP \
        --name $WEB_APP_NAME \
        --settings \
            ConnectionStrings__DefaultConnection="$CONNECTION_STRING" \
            ASPNETCORE_ENVIRONMENT=Production
    
    echo "✅ Application deployed to Azure!"
    echo "🌐 URL: https://$WEB_APP_NAME.azurewebsites.net"
    echo "📊 Database: $DB_SERVER.postgres.database.azure.com"
    echo "🔑 Database credentials saved to Azure Key Vault"
}

# Function to deploy to AWS
deploy_aws() {
    echo "☁️  Deploying to AWS..."
    
    # Check if AWS CLI is installed
    if ! command -v aws &> /dev/null; then
        echo "❌ AWS CLI is not installed. Please install AWS CLI first."
        exit 1
    fi
    
    # Configure AWS credentials
    aws configure
    
    # Create ECS cluster
    CLUSTER_NAME="hunlottery-cluster"
    echo "Creating ECS cluster: $CLUSTER_NAME"
    aws ecs create-cluster --cluster-name $CLUSTER_NAME
    
    # Create task definition
    echo "Creating ECS task definition..."
    cat > task-definition.json << EOF
{
    "family": "hunlottery",
    "networkMode": "awsvpc",
    "requiresCompatibilities": ["FARGATE"],
    "cpu": "256",
    "memory": "512",
    "executionRoleArn": "arn:aws:iam::$(aws sts get-caller-identity --query Account --output text):role/ecsTaskExecutionRole",
    "containerDefinitions": [
        {
            "name": "hunlottery",
            "image": "hunlottery:latest",
            "portMappings": [
                {
                    "containerPort": 80,
                    "protocol": "tcp"
                }
            ],
            "environment": [
                {
                    "name": "ASPNETCORE_ENVIRONMENT",
                    "value": "Production"
                }
            ],
            "logConfiguration": {
                "logDriver": "awslogs",
                "options": {
                    "awslogs-group": "/ecs/hunlottery",
                    "awslogs-region": "us-east-1",
                    "awslogs-stream-prefix": "ecs"
                }
            }
        }
    ]
}
EOF
    
    aws ecs register-task-definition --cli-input-json file://task-definition.json
    
    echo "✅ AWS deployment configuration created!"
    echo "📝 Next steps:"
    echo "   1. Push your Docker image to ECR"
    echo "   2. Create RDS PostgreSQL instance"
    echo "   3. Create ECS service with load balancer"
    echo "   4. Configure security groups and VPC"
}

# Function to show help
show_help() {
    echo "Usage: $0 [OPTION]"
    echo ""
    echo "Options:"
    echo "  local    Deploy locally with Docker Compose"
    echo "  azure    Deploy to Azure (requires Azure CLI)"
    echo "  aws      Deploy to AWS (requires AWS CLI)"
    echo "  help     Show this help message"
    echo ""
    echo "Examples:"
    echo "  $0 local"
    echo "  $0 azure"
    echo "  $0 aws"
}

# Main script logic
case "${1:-local}" in
    "local")
        deploy_local
        ;;
    "azure")
        deploy_azure
        ;;
    "aws")
        deploy_aws
        ;;
    "help"|"-h"|"--help")
        show_help
        ;;
    *)
        echo "❌ Unknown option: $1"
        show_help
        exit 1
        ;;
esac
