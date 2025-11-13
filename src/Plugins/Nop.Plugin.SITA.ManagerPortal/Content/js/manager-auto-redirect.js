// Manager Portal Auto-Redirect Script
// This script checks if the current user is a manager and redirects them to the manager portal

$(document).ready(function() {
    // Only run this on the home page or after login
    if (window.location.pathname === '/' || window.location.pathname === '/login') {
        
        // Check if user has manager role by looking for manager-specific elements or making an AJAX call
        // This is a simple client-side check - in production, you'd want server-side logic
        
        // Look for manager role indicators in the page
        var userInfo = $('.header-links').text() || '';
        var currentUser = $('.account').text() || '';
        
        // Simple check if this looks like a manager account
        if (userInfo.toLowerCase().includes('manager') || 
            currentUser.toLowerCase().includes('manager') ||
            // Check for specific manager email patterns
            userInfo.includes('mashiaes@gmail.com')) {
            
            // Redirect to manager portal
            window.location.href = '/ManagerPortal';
        }
    }
    
    // Alternative approach: Make an AJAX call to check user role
    checkUserRoleAndRedirect();
});

function checkUserRoleAndRedirect() {
    // Only check on home page to avoid infinite redirects
    if (window.location.pathname !== '/' && window.location.pathname !== '/login') {
        return;
    }
    
    $.ajax({
        url: '/ManagerPortal/CheckUserRole',
        type: 'GET',
        success: function(response) {
            if (response && response.isManager && response.shouldRedirect) {
                window.location.href = '/ManagerPortal';
            }
        },
        error: function() {
            // Silently fail - user might not be logged in
        }
    });
}