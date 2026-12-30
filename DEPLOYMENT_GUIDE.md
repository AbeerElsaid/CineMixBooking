# CineMixBooking Admin System - Deployment Guide

## Quick Start

### Prerequisites
- Visual Studio 2026 or later (or dotnet CLI)
- SQL Server 2019 or later
- .NET 8.0 or later SDK
- Existing database connection string

### Step 1: Backup Your Database

```bash
# SQL Server backup (replace with your server/database names)
BACKUP DATABASE CineMixBooking 
TO DISK = 'C:\Backups\CineMixBooking_Pre_AdminSystem.bak'
WITH INIT, COMPRESSION
```

### Step 2: Apply Database Migration

**Option A: Using Visual Studio**
1. Open Package Manager Console in Visual Studio
2. Select `CineMixBooking` as default project
3. Run command:
```powershell
Update-Database
```

**Option B: Using dotnet CLI**
```bash
cd CineMixBooking
dotnet ef database update
```

### Step 3: Verify Migration Success

The migration should:
1. Add `IsOwner` column to `AspNetUsers` table (default: 0)
2. Create new `AuditLogs` table with 8 columns
3. No data loss or table modifications

**Verify in SQL Server**:
```sql
-- Check IsOwner column exists
SELECT TOP 1 * FROM AspNetUsers;

-- Check AuditLogs table exists
SELECT * FROM AuditLogs;
```

### Step 4: Build and Test

```bash
cd CineMixBooking
dotnet build
dotnet run
```

Access: `https://localhost:7xxx/Admin/Users`

### Step 5: Set Owner Flag

The Owner flag is automatically set during database initialization.

**To verify**:
```sql
SELECT Email, IsOwner FROM AspNetUsers WHERE Email = 'your-superadmin@email.com'
```

Should return: `IsOwner = 1`

**If not set, manually update**:
```sql
UPDATE AspNetUsers SET IsOwner = 1 WHERE Email = 'your-superadmin@email.com'
```

---

## Deployment Timeline

| Step | Time | Description |
|------|------|-------------|
| Backup Database | 5-10 min | Create full backup before changes |
| Apply Migration | 1-2 min | Run database update |
| Build Project | 2-3 min | Compile with new features |
| Verify Features | 10-15 min | Test Users and Audit Logs |
| Verify Audit Trail | 5 min | Check logs are created |
| Go Live | Immediate | Deploy to production |

**Total Time**: ~30 minutes

---

## Post-Deployment Verification

### Checklist

- [ ] Database migration applied successfully
- [ ] No errors during migration
- [ ] `IsOwner` column visible in AspNetUsers
- [ ] AuditLogs table created
- [ ] Application builds without errors
- [ ] Admin panel loads correctly
- [ ] Users menu appears in sidebar
- [ ] Audit Logs menu appears in sidebar
- [ ] Can create new user
- [ ] Can view user list
- [ ] Can edit user
- [ ] Can lock/ban user
- [ ] Can unlock user
- [ ] Audit logs created for each action
- [ ] Can filter audit logs
- [ ] Owner account cannot be deleted (error message shown)
- [ ] Cannot lock own account (error message shown)

### Test Workflow

1. **Login as SuperAdmin**
   - Verify you see the Admin panel
   - Click "Users" in sidebar

2. **Create Test User**
   - Click "Add New User"
   - Fill in details
   - Select "Employee" role
   - Click Save
   - Verify success message

3. **Edit Test User**
   - Click edit icon on new user
   - Change first name
   - Click Save
   - Verify change saved

4. **Lock Test User**
   - Click edit icon on test user
   - Click "Lock 1 Day"
   - Confirm
   - Verify user status shows "Temporarily Locked"

5. **Check Audit Logs**
   - Click "Audit Logs" in sidebar
   - Should see: Created User, Edited User, Locked User
   - Filter by action type
   - Filter by user email
   - Click details button on a log

6. **Verify Owner Protection**
   - Find Owner account (shows yellow "Owner" badge)
   - Click edit
   - Verify error message or missing buttons
   - Cannot delete Owner account

---

## Rollback Plan

If anything goes wrong:

### Complete Rollback

```bash
cd CineMixBooking
dotnet ef migrations remove
dotnet ef database update
```

This will:
1. Remove the AuditLogs table
2. Remove the IsOwner column from AspNetUsers
3. Restore database to previous state

### Partial Rollback (Keep IsOwner, Remove Audit Logs)

```sql
DROP TABLE AuditLogs;
```

Then continue using with just the IsOwner feature.

---

## Production Considerations

### Performance

- **Audit Logs Table**: Will grow over time
  - Consider archiving old logs monthly
  - Implement retention policy (keep 1-2 years)
  - Add database index on Timestamp for queries

- **User Queries**: Efficient Identity lookups
  - No N+1 query issues
  - Cached where appropriate

### Security

- **Enable HTTPS**: Required for production
- **Use strong SuperAdmin password**: 15+ characters
- **Enable 2FA**: Consider additional protection
- **Regular backups**: Include AuditLogs table
- **Monitor audit logs**: Review suspicious activity

### Monitoring

```sql
-- Monitor AuditLogs table growth
SELECT 
	COUNT(*) as LogCount,
	MIN(Timestamp) as OldestLog,
	MAX(Timestamp) as NewestLog
FROM AuditLogs;

-- Find most common actions
SELECT TOP 10
	Action,
	COUNT(*) as Count
FROM AuditLogs
GROUP BY Action
ORDER BY Count DESC;

-- Track admin activity by user
SELECT 
	UserEmail,
	COUNT(*) as ActionCount,
	MIN(Timestamp) as FirstAction,
	MAX(Timestamp) as LastAction
FROM AuditLogs
GROUP BY UserEmail
ORDER BY ActionCount DESC;
```

### Maintenance Scripts

**Monthly Maintenance**:
```powershell
# Backup AuditLogs table
$backupPath = "C:\Backups\AuditLogs_$(Get-Date -Format 'yyyy-MM-dd').bak"
# Use BACKUP TABLE or export to CSV

# Check database health
dbcc checkdb

# Reindex for performance
-- (Optional, if performance degrades)
```

---

## Configuration for Different Environments

### Development
- Enable detailed logging
- Keep full audit history
- Test all features regularly

### Staging
- Mirror production settings
- Keep 3 months of audit logs
- Test performance with realistic data volume

### Production
- Minimal logging
- Keep 1-2 years of audit logs
- Monitor performance regularly
- Implement retention policy
- Regular backups (daily)

---

## Common Issues & Solutions

### Issue: Migration Fails

**Symptom**: "Migration failed" or "Invalid SQL"

**Solution**:
1. Verify SQL Server is running
2. Verify connection string is correct
3. Verify database exists
4. Run: `dotnet ef migrations remove` then reapply
5. Check Application Logs folder

### Issue: Owner Account Not Protected

**Symptom**: Can delete/modify Owner account

**Solution**:
1. Check if `IsOwner` column exists:
   ```sql
   SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
   WHERE TABLE_NAME = 'AspNetUsers'
   ```
2. If missing, run migration again
3. Set Owner flag:
   ```sql
   UPDATE AspNetUsers SET IsOwner = 1 
   WHERE Email = 'your-email@domain.com'
   ```

### Issue: Audit Logs Not Created

**Symptom**: No logs appear in AuditLogs table

**Solution**:
1. Verify table exists:
   ```sql
   SELECT * FROM AuditLogs
   ```
2. Check application logs for errors
3. Verify service is registered in Program.cs
4. Try creating a user and check logs immediately

### Issue: "Index out of range" or similar errors

**Solution**:
1. Verify all migrations applied: `dotnet ef migrations list`
2. Clear browser cache (F5 or Ctrl+F5)
3. Restart application
4. Check for recent code changes

---

## Scaling Considerations

### For Large User Base (1000+ users)

1. **Database indexes**:
   ```sql
   CREATE INDEX idx_auditlogs_timestamp ON AuditLogs(Timestamp DESC);
   CREATE INDEX idx_auditlogs_userid ON AuditLogs(UserId);
   CREATE INDEX idx_auditlogs_email ON AuditLogs(UserEmail);
   ```

2. **Archive old logs**:
   ```sql
   -- Move logs older than 1 year to archive table
   INSERT INTO AuditLogs_Archive
   SELECT * FROM AuditLogs 
   WHERE Timestamp < DATEADD(YEAR, -1, GETDATE());

   DELETE FROM AuditLogs 
   WHERE Timestamp < DATEADD(YEAR, -1, GETDATE());
   ```

3. **Pagination** in AuditLogs view (future enhancement)

4. **Caching** for role lookups

---

## Post-Deployment Support

### Monitor These Metrics

1. **Application Performance**
   - Page load times
   - Database query times
   - API response times

2. **Database Performance**
   - AuditLogs table growth
   - Query performance
   - Backup duration

3. **Security**
   - Audit log suspicious patterns
   - Failed login attempts
   - Unauthorized access attempts

### Regular Maintenance Tasks

**Weekly**:
- Review audit logs for suspicious activity
- Check application logs for errors
- Verify backups completed successfully

**Monthly**:
- Archive audit logs if needed
- Run database maintenance
- Performance analysis
- Security audit

**Quarterly**:
- Review and update retention policies
- Performance optimization
- Disaster recovery drill

---

## Rollback Procedure (If Needed)

### Scenario 1: Critical Bug Found

1. Stop application
2. Restore database from backup:
   ```bash
   RESTORE DATABASE CineMixBooking 
   FROM DISK = 'C:\Backups\CineMixBooking_Pre_AdminSystem.bak'
   WITH REPLACE
   ```
3. Revert code to previous version
4. Restart application

### Scenario 2: Keep Database, Revert Code

1. Remove migrations:
   ```bash
   dotnet ef migrations remove
   dotnet ef database update
   ```
2. Revert code
3. Rebuild and deploy

---

## Support Contacts

| Issue | Contact | Response Time |
|-------|---------|---|
| Database issues | DBA | 1 hour |
| Application bugs | Dev Team | 2 hours |
| Performance issues | DevOps | 2 hours |
| Security concerns | Security Team | 30 min |

---

## Sign-Off

**Pre-Deployment**:
- [ ] Manager approval obtained
- [ ] DBA review completed
- [ ] Security audit passed
- [ ] Backup verified
- [ ] Rollback plan documented

**Deployment**:
- [ ] Backup created: ___________
- [ ] Migration applied by: ___________
- [ ] Verification completed by: ___________
- [ ] Go-live approved by: ___________

**Post-Deployment**:
- [ ] All features verified working
- [ ] No errors in logs
- [ ] Performance acceptable
- [ ] Audit logs confirming actions
- [ ] All stakeholders notified

---

**Deployment Date**: ___________  
**Deployed By**: ___________  
**Reviewed By**: ___________  

---

## Quick Reference

**To check if deployed**:
1. Login to admin panel
2. Click "Users" in sidebar
3. If page loads, deployment successful

**To check audit logs**:
1. Click "Audit Logs" in sidebar
2. See list of admin actions

**To rollback**:
```bash
dotnet ef migrations remove
dotnet ef database update
```

---

**For detailed documentation, see**: ADMIN_SYSTEM_IMPLEMENTATION.md  
**For user guide, see**: ADMIN_QUICK_REFERENCE.md
