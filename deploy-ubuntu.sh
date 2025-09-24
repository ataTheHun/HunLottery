#!/bin/bash

# HunLottery Deployment Script for Ubuntu
# Run this script on your DigitalOcean Ubuntu droplet

set -e

echo "🚀 Starting HunLottery deployment..."

# Update system
echo "📦 Updating system packages..."
sudo apt update && sudo apt upgrade -y

# Install .NET 8.0
echo "🔧 Installing .NET 8.0..."
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
sudo apt update
sudo apt install -y dotnet-sdk-8.0

# Install PostgreSQL
echo "🐘 Installing PostgreSQL..."
sudo apt install -y postgresql postgresql-contrib

# Install Nginx
echo "🌐 Installing Nginx..."
sudo apt install -y nginx

# Install PM2 for process management
echo "⚙️ Installing PM2..."
sudo npm install -g pm2

# Create application directory
echo "📁 Creating application directory..."
sudo mkdir -p /lot
sudo chown -R $USER:$USER /lot

# Copy application files (you'll need to upload your project files here)
echo "📋 Please upload your project files to /lot/"
echo "You can use SCP, SFTP, or Git to upload your files"

# Configure PostgreSQL
echo "🔐 Configuring PostgreSQL..."
sudo -u postgres psql << EOF
CREATE DATABASE hunlottery;
CREATE USER hunlottery_user WITH PASSWORD 'your_secure_password_here';
GRANT ALL PRIVILEGES ON DATABASE hunlottery TO hunlottery_user;
\q
EOF

# Create systemd service
echo "🔧 Creating systemd service..."
sudo tee /etc/systemd/system/hunlottery.service > /dev/null << EOF
[Unit]
Description=HunLottery ASP.NET Core App
After=network.target

[Service]
Type=notify
User=www-data
Group=www-data
WorkingDirectory=/lot
ExecStart=/usr/bin/dotnet /lot/HunLottery.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=hunlottery
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
EOF

# Configure Nginx
echo "🌐 Configuring Nginx..."
sudo tee /etc/nginx/sites-available/hunlottery > /dev/null << EOF
server {
    listen 80;
    server_name your_domain.com www.your_domain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
        proxy_cache_bypass \$http_upgrade;
    }
}
EOF

# Enable Nginx site
sudo ln -s /etc/nginx/sites-available/hunlottery /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx

# Enable firewall
echo "🔥 Configuring firewall..."
sudo ufw allow 'Nginx Full'
sudo ufw allow ssh
sudo ufw --force enable

echo "✅ Deployment script completed!"
echo ""
echo "📋 Next steps:"
echo "1. Upload your project files to /lot/"
echo "2. Update the connection string in appsettings.json"
echo "3. Run database migrations"
echo "4. Start the service"
echo ""
echo "🔧 Commands to run after uploading files:"
echo "cd /lot"
echo "dotnet ef database update"
echo "sudo systemctl start hunlottery"
echo "sudo systemctl enable hunlottery"
echo "sudo systemctl status hunlottery"
