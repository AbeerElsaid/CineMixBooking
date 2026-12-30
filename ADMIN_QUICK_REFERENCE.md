# CineMixBooking Admin Quick Reference Guide

## Accessing the Admin Panel

1. **Admin Dashboard**: Navigate to `/Admin/Dashboard`
2. **Users Management**: Click "Users" in the sidebar
3. **Audit Logs**: Click "Audit Logs" in the sidebar

**Requirement**: Must be logged in as a SuperAdmin

---

## User Management

### Create a New User

1. Click **Admin → Users** in sidebar
2. Click **[+ Add New User]** button
3. Fill in:
   - First Name
   - Last Name
   - Email (must be unique)
   - Password (requires uppercase, lowercase, digit, special char, min 8 chars)
   - City (optional)
   - Address (optional)
   - Role (dropdown)
4. Click **[Save]**
5. Action logged to Audit Log

**Available Roles**:
- **SuperAdmin** - Full system access, can manage all users
- **Admin** - Can create/manage content
- **Supervisor** - Oversees operations
- **Employee** - Staff member
- **Customer** - Regular user

---

### View All Users

1. Click **Admin → Users** in sidebar
2. Table displays:
   - User name
   - Email
   - Role
   - Status badge
   - Quick action buttons

**Status Badges**:
- 🟨 **Owner** - Primary SuperAdmin (protected, cannot be modified)
- 🟩 **Active** - User can log in normally
- 🟨 **Temporarily Locked** - User locked for X days, cannot log in
- 🔴 **Permanently Banned** - User banned indefinitely (100 years)

---

### View User Details

1. Click **Admin → Users**
2. Click **👁 (eye icon)** on user row
3. View:
   - Personal information
   - Account status
   - Roles assigned
   - Lockout information

---

### Edit User Information

1. Click **Admin → Users**
2. Click **✏️ (pencil icon)** on user row
3. Edit:
   - First Name
   - Last Name
   - City
   - Address
4. Click **[Save Changes]**

**Note**: Cannot edit the Owner account

---

### Lock User Temporarily

**When to use**: Suspicious activity, password reset needed, temporary access denial

1. Click **Admin → Users**
2. Click **✏️** on user row
3. Under "Account Actions", choose:
   - **Lock 1 Day** - For 24 hours
   - **Lock 7 Days** - For one week
   - **Lock 30 Days** - For one month
4. Confirm in popup
5. User cannot log in until lockout expires
6. Action logged

**Note**: Cannot lock your own account or the Owner account

---

### Permanently Ban User

**When to use**: Violations, abuse, termination

1. Click **Admin → Users**
2. Click **✏️** on user row
3. Under "Account Actions", click **[Ban Permanently]**
4. Confirm: "Are you sure? This action cannot be easily undone."
5. User is locked out for ~100 years
6. Action logged

**To reverse**: Click unlock button (requires SuperAdmin)

---

### Unlock User

**When to use**: Restore access after temporary lock or ban

1. Click **Admin → Users**
2. Click **✏️** on locked user
3. If locked, the **[Unlock User]** button appears
4. Click it and confirm
5. User can log in again
6. Action logged

---

### Delete User

**Warning**: This permanently removes the user and all associated data!

1. Click **Admin → Users**
2. Click **✏️** on user row
3. Scroll to "Delete User" section
4. Click **[🗑️ Delete User]**
5. Confirm in popup: "Are you sure you want to permanently delete...?"
6. User is deleted
7. Action logged

**Note**:
- Cannot delete your own account
- Cannot delete the Owner account
- Cannot delete other SuperAdmins (only the Owner can delete them)

---

### Change User Role

1. Click **Admin → Users**
2. Click **✏️** on user row
3. Use role dropdown (if available)
4. Select new role
5. Confirm change
6. Action logged

**Permission Rules**:
- Any SuperAdmin can change most users' roles
- Cannot change the Owner's role (Owner is locked to SuperAdmin)
- Cannot change your own role

---

## Owner Account Protection

**What is the Owner account?**
- Primary SuperAdmin seeded during setup
- Shows yellow "Owner" badge
- Protected from modification or deletion

**Why protected?**
- Prevents accidental/intentional lockout of all admins
- Ensures system always has at least one trusted admin
- Security best practice

**What is restricted?**
- Cannot edit Owner's profile
- Cannot change Owner's role
- Cannot lock/ban Owner
- Cannot delete Owner

**If Owner is locked out?**
- Access database directly or
- Contact system administrator with database access or
- Restore from backup

---

## Audit Logs

### View All Audit Logs

1. Click **Admin → Audit Logs** in sidebar
2. Table displays all administrative actions in reverse chronological order (newest first)
3. Each row shows:
   - **Timestamp** - When action occurred (UTC)
   - **User** - Who performed the action + their role
   - **Action** - What was done (Created User, Deleted Movie, etc.)
   - **Entity** - What type of object (User, Movie, Cinema, etc.)
   - **Details** - Description of the change
   - View details button

---

### Filter Audit Logs

**By Action Type**:
1. Use "Action" dropdown
2. Select action to filter by
3. Click **[Search]**

**Available Actions**:
- Created User
- Edited User
- Changed Role
- Locked User
- Banned User
- Unlocked User
- Deleted User
- (Future: Movie, Cinema, Category, Actor actions)

**By User Email**:
1. Enter email in "User Email" field
2. Click **[Search]**
3. Shows only logs from that user

**By Date**:
1. Use date picker for "Date" field
2. Select date to filter
3. Click **[Search]**
4. Shows only logs from that day

**Clear Filters**:
- Click **[Clear Filters]** link at top right
- Returns to full log view

---

### View Audit Log Details

1. Click **Admin → Audit Logs**
2. Click **👁** button on log entry
3. View full entry:
   - Timestamp (UTC)
   - User email and role
   - Action and target entity
   - Full details text
   - User ID (technical reference)

---

## Security Best Practices

### For SuperAdmins:

1. **Protect your account**:
   - Use strong password (uppercase, lowercase, number, special char)
   - Don't share login with others
   - Use only on secure computers

2. **Review audit logs regularly**:
   - Check for unusual activities
   - Look for unexpected user deletions/changes
   - Monitor login patterns

3. **Be careful with destructive actions**:
   - Always confirm delete operations
   - Verify user identity before making changes
   - Consider locking instead of banning when possible

4. **Protect the Owner account**:
   - Don't attempt to modify/delete it
   - Keep Owner credentials very secure
   - System prevents most modifications, but respect the protection

5. **Never**:
   - Share SuperAdmin passwords
   - Log in from public computers
   - Leave admin panel unattended while logged in
   - Delete users without verification

---

## Troubleshooting

### "You cannot lock the Owner account"
- Trying to lock the primary SuperAdmin
- Owner protection prevents this
- Only the Owner can manage their own lockout status

### "You cannot lock your own account"
- Trying to lock yourself
- System prevents self-harm
- Contact another SuperAdmin if you need to restrict your own access

### "Failed to change role"
- Check user exists (not deleted by another admin)
- Verify role name is correct
- Try again, may be temporary issue

### User still locked after unlock?
- Refresh page
- Check audit logs to verify unlock succeeded
- Try locking and unlocking again
- Contact database admin if persists

### Audit log entry missing?
- Logs are created immediately
- Filter to verify it's there (might be on different page)
- Check timestamp and filter accordingly
- System logs all SuperAdmin actions

---

## Common Workflows

### Onboarding New Staff

1. Create user account (Users → Add New User)
   - Set role to: Supervisor/Employee/Admin as needed
   - Use temporary password (user should change on first login)
2. Email user their credentials
3. Verify they can log in
4. Adjust permissions/role if needed
5. Check audit log to confirm creation

### Handling Suspicious Account

1. Temporarily lock user (Users → Edit → Lock 7 Days)
2. Investigate activities in Audit Logs
3. If innocent: unlock user
4. If confirmed threat: permanently ban user
5. Document reason in audit log details

### Offboarding Staff

1. Lock user account (Users → Edit → Lock 1 Day)
   - Gives grace period to transfer work
2. After transfer complete: Delete user
   - Choose permanent ban if serious
3. Verify in Audit Logs

### Investigating Admin Actions

1. Go to Audit Logs
2. Filter by action type (e.g., "Deleted Movie")
3. Filter by user email
4. Check timestamp and details
5. Contact admin if action seems unauthorized

---

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+K` | Search (browser search, not implemented yet) |
| `Alt+A` | Go to Admin panel (browser-dependent) |

---

## Support & Help

### For Technical Issues:
- Check browser console (F12) for errors
- Review audit logs for related actions
- Contact system administrator
- Check application logs on server

### For Access Issues:
- Verify you're logged in as SuperAdmin
- Check status badges match expectations
- Try logging out and back in
- Contact another SuperAdmin

---

## Important Reminders

✅ **DO**:
- Review audit logs regularly
- Use strong passwords
- Confirm before deleting users
- Document significant actions
- Protect the Owner account
- Use appropriate roles for users

❌ **DON'T**:
- Share SuperAdmin login
- Delete users without verification
- Attempt to modify Owner account
- Reuse passwords across systems
- Leave admin panel unattended
- Ignore suspicious audit log entries

---

**Last Updated**: 2026-12-29  
**Version**: 1.0  
**Status**: Ready for Production
