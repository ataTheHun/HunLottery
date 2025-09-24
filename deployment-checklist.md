# HunLottery Deployment Checklist

## Pre-Deployment
- [ ] DigitalOcean droplet created (Ubuntu 22.04 LTS)
- [ ] SSH access configured
- [ ] Domain name pointed to droplet IP (optional)
- [ ] Application files ready for upload

## Deployment Steps
- [ ] Connect to droplet via SSH
- [ ] Run deployment script or install dependencies manually
- [ ] Upload application files to `/lot/`
- [ ] Configure PostgreSQL database
- [ ] Update connection string in `appsettings.Production.json`
- [ ] Run database migrations: `dotnet ef database update`
- [ ] Configure Nginx reverse proxy
- [ ] Create and enable systemd service
- [ ] Configure firewall
- [ ] Test application access

## Post-Deployment
- [ ] Verify application is accessible via browser
- [ ] Check all functionality works (number selection, analysis, etc.)
- [ ] Set up SSL certificate (optional)
- [ ] Configure monitoring
- [ ] Set up automated backups
- [ ] Document any custom configurations

## Security Checklist
- [ ] Changed default database password
- [ ] Configured SSH key authentication
- [ ] Enabled firewall
- [ ] Updated system packages
- [ ] Set up fail2ban (optional)
- [ ] Configured SSL certificate (optional)

## Files to Upload
- [ ] All project files (Controllers, Models, Views, etc.)
- [ ] `appsettings.Production.json`
- [ ] `HunLottery.csproj`
- [ ] `Program.cs`
- [ ] All migration files
- [ ] `wwwroot` folder with static assets

## Database Setup
- [ ] PostgreSQL installed and running
- [ ] Database `hunlottery` created
- [ ] User `hunlottery_user` created with proper permissions
- [ ] Connection string updated in configuration
- [ ] Migrations applied successfully

## Service Configuration
- [ ] Systemd service file created
- [ ] Service enabled to start on boot
- [ ] Service started and running
- [ ] Nginx configured as reverse proxy
- [ ] Nginx enabled and running

## Testing
- [ ] Application loads in browser
- [ ] Number selection works
- [ ] Covering number generation works
- [ ] Analysis functionality works
- [ ] Date filtering works
- [ ] All buttons and features functional

## Monitoring
- [ ] Application logs accessible
- [ ] Nginx logs accessible
- [ ] Service status monitoring
- [ ] Uptime monitoring configured (optional)
