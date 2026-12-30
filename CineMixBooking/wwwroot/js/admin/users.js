/* Admin Users Management JavaScript */

/**
 * Load SweetAlert2 for confirmations
 * Usage: Include SweetAlert2 CDN in your layout
 */

/**
 * Confirm delete action with SweetAlert
 * @param {string} userId - The ID of the user to delete
 * @param {string} userEmail - The email of the user to delete
 */
function confirmDeleteUser(userId, userEmail) {
    if (typeof Swal === 'undefined') {
        console.error('SweetAlert2 is not loaded');
        return;
    }

    confirmAction({
        title: 'Delete User',
        text: `Are you sure you want to permanently delete ${userEmail}? This action cannot be undone.`,
        icon: 'warning',
        confirmText: 'Yes, delete it!',
        cancelText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            performDeleteUser(userId);
        }
    });
}

/**
 * Perform the delete action via fetch and show a toast
 * @param {string} userId - The ID of the user to delete
 */
function performDeleteUser(userId) {
    const formData = new FormData();
    formData.append('id', userId);

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    fetch('/Admin/Users/Delete/' + encodeURIComponent(userId), {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            setTimeout(() => location.reload(), 800);
        } else {
            showToast('error', data.message || 'Failed to delete user.');
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showToast('error', 'Failed to delete user');
    });
}

/**
 * Get the URL for user deletion (should be customized based on your routing)
 * @param {string} userId - The user ID
 * @returns {string} The delete endpoint URL
 */
function getDeleteUserUrl(userId) {
    // This should match your UsersController.Delete action URL
    return `/Admin/Users/Delete/${userId}`;
}

/**
 * Lock user temporarily
 * @param {string} userId - The ID of the user to lock
 * @param {number} days - Number of days to lock
 */
function lockUserTemporarily(userId, days) {
    if (typeof Swal === 'undefined') {
        console.error('SweetAlert2 is not loaded');
        return;
    }

    confirmAction({
        title: 'Lock User',
        text: `Lock this user for ${days} day(s)? They will not be able to log in.`,
        icon: 'warning',
        confirmText: 'Yes, lock it!',
        cancelText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            performLockUser(userId, days);
        }
    });
}

/**
 * Perform the lock action
 * @param {string} userId - The user ID
 * @param {number} days - Number of days to lock
 */
function performLockUser(userId, days) {
    const formData = new FormData();
    formData.append('id', userId);
    formData.append('days', days);

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    fetch(`/Admin/Users/Lock`, {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            setTimeout(() => location.reload(), 800);
        } else {
            showToast('error', data.message || 'Operation failed.');
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showToast('error', 'Failed to lock user');
    });
}

/**
 * Ban user permanently
 * @param {string} userId - The ID of the user to ban
 */
function banUserPermanently(userId) {
    if (typeof Swal === 'undefined') {
        console.error('SweetAlert2 is not loaded');
        return;
    }

    confirmAction({
        title: 'Permanently Ban User',
        text: 'Are you sure? This action will permanently ban the user.',
        icon: 'error',
        confirmText: 'Yes, ban permanently!',
        cancelText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            performBanUser(userId);
        }
    });
}

/**
 * Perform the ban action
 * @param {string} userId - The user ID
 */
function performBanUser(userId) {
    const formData = new FormData();
    formData.append('id', userId);

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    fetch(`/Admin/Users/Ban`, {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            setTimeout(() => location.reload(), 800);
        } else {
            showToast('error', data.message || 'Operation failed.');
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showToast('error', 'Failed to ban user');
    });
}

/**
 * Unlock user
 * @param {string} userId - The ID of the user to unlock
 */
function unlockUser(userId) {
    if (typeof Swal === 'undefined') {
        console.error('SweetAlert2 is not loaded');
        return;
    }

    confirmAction({
        title: 'Unlock User',
        text: 'Are you sure you want to unlock this user?',
        icon: 'info',
        confirmText: 'Yes, unlock!',
        cancelText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            performUnlockUser(userId);
        }
    });
}

/**
 * Perform the unlock action
 * @param {string} userId - The user ID
 */
function performUnlockUser(userId) {
    const formData = new FormData();
    formData.append('id', userId);

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    fetch(`/Admin/Users/Unlock`, {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            setTimeout(() => location.reload(), 800);
        } else {
            showToast('error', data.message || 'Operation failed.');
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showToast('error', 'Failed to unlock user');
    });
}

/**
 * Change user role
 * @param {string} userId - The ID of the user
 * @param {string} newRole - The new role to assign
 */
function changeUserRole(userId, newRole) {
    if (typeof Swal === 'undefined') {
        console.error('SweetAlert2 is not loaded');
        return;
    }

    confirmAction({
        title: 'Change User Role',
        text: `Are you sure you want to change this user's role to ${newRole}?`,
        icon: 'info',
        confirmText: 'Yes, change role!',
        cancelText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            performChangeRole(userId, newRole);
        }
    });
}

/**
 * Perform the role change action
 * @param {string} userId - The user ID
 * @param {string} newRole - The new role
 */
function performChangeRole(userId, newRole) {
    const formData = new FormData();
    formData.append('id', userId);
    formData.append('newRole', newRole);

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    fetch(`/Admin/Users/ChangeRole`, {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            setTimeout(() => location.reload(), 800);
        } else {
            showToast('error', data.message || 'Operation failed.');
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showToast('error', 'Failed to change role');
    });
}

/**
 * Create CSRF token input element
 * @returns {HTMLInputElement|null} The CSRF token input or null if not found
 */
function createCsrfTokenInput() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    if (token) {
        const input = document.createElement('input');
        input.type = 'hidden';
        input.name = '__RequestVerificationToken';
        input.value = token;
        return input;
    }
    return null;
}

/**
 * Initialize user management page
 */
function initializeUserManagement() {
    console.log('User Management initialized');
    // Add any initialization logic here
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', initializeUserManagement);
