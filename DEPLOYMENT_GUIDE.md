# HunLottery Deployment Guide for DigitalOcean Ubuntu

## Prerequisites

1. **DigitalOcean Droplet**: Ubuntu 22.04 LTS (recommended)
2. **Domain name** (optional but recommended)
3. **SSH access** to your droplet

## Step 1: Create DigitalOcean Droplet

1. Go to [DigitalOcean](https://www.digitalocean.com/)
2. Create a new droplet:
   - **Image**: Ubuntu 22.04 LTS
   - **Size**: Basic plan, $6/month (1GB RAM) minimum
   - **Authentication**: SSH Key (recommended) or Password
   - **Hostname**: hunlottery (or your preferred name)

## Step 2: Connect to Your Droplet

```bash
ssh root@your_droplet_ip
# or
ssh root@your_domain.com
```

## Step 3: Run the Deployment Script

1. **Download and run the deployment script**:
```bash
wget https://raw.githubusercontent.com/your-repo/hunlottery/main/deploy-ubuntu.sh
chmod +x deploy-ubuntu.sh
./deploy-ubuntu.sh
```

2. **Or manually run the commands** (if you prefer step-by-step):
```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install .NET 8.0
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
sudo apt update
sudo apt install -y dotnet-sdk-8.0

# Install PostgreSQL
sudo apt install -y postgresql postgresql-contrib

# Install Nginx
sudo apt install -y nginx

# Install PM2 (optional, for process management)
sudo npm install -g pm2
```

## Step 4: Upload Your Application

### Option A: Using SCP (from your local machine)
```bash
# From your local machine, upload the entire project
scp -r ./HunLottery root@your_droplet_ip:/lot/
```

### Option B: Using Git (recommended)
```bash
# On the droplet
cd /lot
git clone https://github.com/your-username/your-repo.git .
```

### Option C: Using SFTP
Use an SFTP client like FileZilla to upload your files to `/lot/`

## Step 5: Configure Database

1. **Set up PostgreSQL**:
```bash
sudo -u postgres psql
```

2. **Create database and user**:
```sql
CREATE DATABASE hunlottery;
CREATE USER hunlottery_user WITH PASSWORD 'your_secure_password_here';
GRANT ALL PRIVILEGES ON DATABASE hunlottery TO hunlottery_user;
\q
```

3. **Update connection string** in `appsettings.Production.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=hunlottery;Username=hunlottery_user;Password=your_secure_password_here"
  }
}
```

## Step 6: Run Database Migrations

```bash
cd /lot
dotnet ef database update
```

## Step 7: Configure Nginx

1. **Create Nginx configuration**:
```bash
sudo nano /etc/nginx/sites-available/hunlottery
```

2. **Add the following configuration**:
```nginx
server {
    listen 80;
    server_name your_domain.com www.your_domain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
```

3. **Enable the site**:
```bash
sudo ln -s /etc/nginx/sites-available/hunlottery /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

## Step 8: Create Systemd Service

1. **Create service file**:
```bash
sudo nano /etc/systemd/system/hunlottery.service
```

2. **Add the following content**:
```ini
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
```

3. **Enable and start the service**:
```bash
sudo systemctl daemon-reload
sudo systemctl enable hunlottery
sudo systemctl start hunlottery
sudo systemctl status hunlottery
```

## Step 9: Configure Firewall

```bash
sudo ufw allow 'Nginx Full'
sudo ufw allow ssh
sudo ufw --force enable
```

## Step 10: SSL Certificate (Optional but Recommended)

1. **Install Certbot**:
```bash
sudo apt install certbot python3-certbot-nginx
```

2. **Get SSL certificate**:
```bash
sudo certbot --nginx -d your_domain.com -d www.your_domain.com
```

## Step 11: Verify Deployment

1. **Check if the service is running**:
```bash
sudo systemctl status hunlottery
```

2. **Check Nginx status**:
```bash
sudo systemctl status nginx
```

3. **View application logs**:
```bash
sudo journalctl -u hunlottery -f
```

4. **Test the application**:
   - Visit `http://your_droplet_ip` or `http://your_domain.com`
   - You should see the HunLottery application

## Troubleshooting

### Common Issues:

1. **Service won't start**:
   ```bash
   sudo journalctl -u hunlottery -f
   ```

2. **Database connection issues**:
   - Check PostgreSQL is running: `sudo systemctl status postgresql`
   - Verify connection string in `appsettings.Production.json`

3. **Nginx 502 Bad Gateway**:
   - Check if the app is running: `sudo systemctl status hunlottery`
   - Check app logs: `sudo journalctl -u hunlottery -f`

4. **Permission issues**:
   ```bash
   sudo chown -R www-data:www-data /lot
   sudo chmod -R 755 /lot
   ```

### Useful Commands:

```bash
# Restart the application
sudo systemctl restart hunlottery

# Restart Nginx
sudo systemctl restart nginx

# View application logs
sudo journalctl -u hunlottery -f

# Check Nginx logs
sudo tail -f /var/log/nginx/error.log

# Update the application
cd /lot
git pull
dotnet ef database update
sudo systemctl restart hunlottery
```

## Security Considerations

1. **Change default passwords**
2. **Keep system updated**: `sudo apt update && sudo apt upgrade`
3. **Use SSH keys instead of passwords**
4. **Configure fail2ban** for additional security
5. **Regular backups** of your database

## Monitoring

Consider setting up monitoring with:
- **Uptime monitoring**: UptimeRobot, Pingdom
- **Server monitoring**: DigitalOcean monitoring, New Relic
- **Log aggregation**: ELK Stack, Splunk

## Backup Strategy

1. **Database backups**:
```bash
# Create backup
sudo -u postgres pg_dump hunlottery > backup_$(date +%Y%m%d_%H%M%S).sql

# Restore backup
sudo -u postgres psql hunlottery < backup_file.sql
```

2. **Application backups**:
```bash
# Backup application files
tar -czf hunlottery_backup_$(date +%Y%m%d_%H%M%S).tar.gz /lot/
```

Your HunLottery application should now be successfully deployed and running on your DigitalOcean Ubuntu droplet! 🎉
