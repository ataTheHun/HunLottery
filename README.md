# HunLottery - Lottery Number Analysis System

A web application for analyzing lottery numbers using covering number generation algorithms. This system generates optimal covering numbers from a selected set and analyzes historical lottery data for matches.

## Features

- **Interactive Number Selection**: Beautiful lottery ticket interface for selecting 20 numbers from 1-49
- **Covering Number Generation**: Advanced algorithm that generates optimal covering numbers (typically 85 numbers)
- **Historical Analysis**: Analyzes historical lottery data against generated covering numbers
- **Match Reporting**: Detailed reports showing 3, 4, 5, and 6 number matches
- **Responsive Design**: Modern, mobile-friendly interface

## Technology Stack

- **Backend**: ASP.NET Core 8.0 (C#)
- **Frontend**: Razor Pages with Bootstrap 5
- **Database**: PostgreSQL
- **Deployment**: Docker containers on Linux

## Cost-Effective Deployment

This application is designed for cost-effective cloud deployment:

- **Linux VMs**: Much cheaper than Windows VMs
- **Docker Containers**: Easy scaling and deployment
- **PostgreSQL**: Open-source database
- **Minimal Resources**: Optimized for small to medium workloads

## Quick Start

### Prerequisites

- .NET 8.0 SDK
- Docker and Docker Compose
- PostgreSQL (if running locally)

### Local Development

1. **Clone and setup**:
   ```bash
   git clone <repository>
   cd HunLottery
   ```

2. **Configure database connection**:
   Update `appsettings.json` with your PostgreSQL connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=lottery;Username=your_username;Password=your_password"
     }
   }
   ```

3. **Run database migrations**:
   ```bash
   dotnet ef database update
   ```

4. **Start the application**:
   ```bash
   dotnet run
   ```

5. **Access the application**:
   Open `https://localhost:5001` in your browser

### Docker Deployment

1. **Using Docker Compose** (recommended):
   ```bash
   docker-compose up -d
   ```

2. **Access the application**:
   Open `http://localhost:5000` in your browser

### Manual Docker Build

1. **Build the image**:
   ```bash
   docker build -t hunlottery .
   ```

2. **Run with PostgreSQL**:
   ```bash
   docker run -d --name hunlottery-db -e POSTGRES_DB=lottery -e POSTGRES_USER=lottery_user -e POSTGRES_PASSWORD=lottery_password -p 5432:5432 postgres:15
   docker run -d --name hunlottery-app -p 5000:80 --link hunlottery-db:db -e ConnectionStrings__DefaultConnection="Host=db;Database=lottery;Username=lottery_user;Password=lottery_password" hunlottery
   ```

## Database Setup

The application expects a PostgreSQL database with the following tables:

### lotto_649
Historical lottery data with columns:
- `sequence_number` (INTEGER, PRIMARY KEY)
- `draw_date` (TIMESTAMP)
- `number1` through `number6` (INTEGER)

### winning_numbers
Analysis results with columns:
- `id` (SERIAL, PRIMARY KEY)
- `sequence_number` (INTEGER)
- `draw_date` (TIMESTAMP)
- `winning_numbers` (TEXT)
- `covering_number` (TEXT)
- `match_count` (INTEGER)

## Usage

1. **Select Numbers**: Choose 20 numbers from the lottery grid (default numbers are pre-selected)
2. **Set Parameters**: Choose minimum match threshold (3, 4, 5, or 6 numbers)
3. **Generate Covering Numbers**: Click to generate optimal covering numbers
4. **Analyze Historical Data**: Run analysis against your historical lottery data
5. **View Results**: Review detailed analysis of matches and winning patterns

## Algorithm Details

The covering number generation uses a greedy set cover algorithm:

- **Input**: 20 selected numbers from 1-49
- **Parameters**: v=20, k=6, t=3 (guarantees ≥3 overlap)
- **Output**: ~85 covering numbers (6-number combinations)
- **Coverage**: Every possible 6-number combination has at least 3 numbers in common with at least one covering number

## Cloud Deployment Options

### Azure
- **App Service**: Easy deployment with built-in PostgreSQL
- **Container Instances**: Cost-effective for small workloads
- **Virtual Machines**: Full control with Linux VMs

### AWS
- **ECS Fargate**: Serverless containers
- **EC2**: Linux instances with Docker
- **RDS**: Managed PostgreSQL database

### Google Cloud
- **Cloud Run**: Serverless containers
- **Compute Engine**: Linux VMs
- **Cloud SQL**: Managed PostgreSQL

## Performance Considerations

- **Database Indexing**: Optimized for query performance
- **Caching**: Consider Redis for high-traffic scenarios
- **Load Balancing**: Multiple container instances for scaling
- **CDN**: Static assets can be served from CDN

## Security

- **Database Security**: Use strong passwords and network security groups
- **HTTPS**: Always use SSL/TLS in production
- **Environment Variables**: Store sensitive configuration in environment variables
- **Input Validation**: All user inputs are validated

## Monitoring

- **Application Logs**: Structured logging with Serilog
- **Database Monitoring**: PostgreSQL performance metrics
- **Health Checks**: Built-in ASP.NET Core health checks
- **Metrics**: Consider Application Insights or similar

## Cost Optimization

- **Right-sizing**: Start with small instances and scale up
- **Reserved Instances**: For predictable workloads
- **Spot Instances**: For non-critical workloads
- **Database Optimization**: Proper indexing and query optimization

## Support

For issues and questions:
1. Check the application logs
2. Verify database connectivity
3. Ensure all environment variables are set
4. Check Docker container health

## License

This project is for educational and personal use. Please ensure compliance with local lottery regulations.
