
$(document).ready(function () {
  // Check if RFQ is saved (you may need to adjust this based on your backend logic)
  var rfqId = '@Model.RfqId'; // Assuming RfqId is available in the model
  var isRfqSaved = rfqId && rfqId !== '' && rfqId !== '0';



  // ========================================
  // DELETE RFQ MODAL FUNCTIONALITY
  // ========================================

  // Show modal when delete button is clicked
  $('#delete-rfq-button').on('click', function (e) {
    e.preventDefault();
    $('#delete-rfq-modal').fadeIn(200);
    $('body').css('overflow', 'hidden'); // Prevent background scrolling
  });

  // Close modal function
  function closeDeleteModal() {
    $('#delete-rfq-modal').fadeOut(200);
    $('body').css('overflow', ''); // Restore scrolling
  }

  // Close modal on cancel button
  $('.rfq-modal-btn-cancel, .rfq-modal-close').on('click', closeDeleteModal);

  // Close modal when clicking overlay
  $('.rfq-modal-overlay').on('click', closeDeleteModal);

  // Close modal on ESC key
  $(document).on('keydown', function (e) {
    if (e.key === 'Escape' && $('#delete-rfq-modal').is(':visible')) {
      closeDeleteModal();
    }
  });

  // Handle delete confirmation
  $('.rfq-modal-btn-delete').on('click', function () {
    var $deleteBtn = $(this);
    var $cancelBtn = $('.rfq-modal-btn-cancel');

    // Disable buttons and show loading state
    $deleteBtn.prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> Deleting...');
    $cancelBtn.prop('disabled', true);

    // Show loading overlay
    showLoadingOverlay('Deleting RFQ and clearing cart...');

    $.ajax({
      url: '@Url.Action("DeleteRfqCart", "RFQCart")',
      type: 'POST',
      timeout: 30000, // 30 second timeout
      success: function (data) {
        if (data.success) {
          console.log(' RFQ and cart items deleted successfully');

          // Hide loading overlay
          hideLoadingOverlay();

          // Close modal
          closeDeleteModal();

          // Show success notification
          showNotification('success', 'RFQ and cart items deleted successfully');

          // Set flag to prevent auto-load of deleted RFQ
          window.rfqDeleted = true;

          // Redirect to homepage
          console.log(' Redirecting to homepage...');
          setTimeout(function () {
            window.location.href = '@Url.RouteUrl("Homepage")';
          }, 1500);
        } else {
          console.error(' Delete failed:', data.message);
          hideLoadingOverlay();
          closeDeleteModal();
          showNotification('error', '? ' + (data.message || 'Failed to delete RFQ'));

          // Re-enable buttons
          $deleteBtn.prop('disabled', false).html('<i class="fa fa-trash"></i> Yes, Delete RFQ');
          $cancelBtn.prop('disabled', false);
        }
      },
      error: function (xhr, status, error) {
        console.error('? Delete RFQ AJAX error:', error);
        console.error('Status:', status);
        console.error('Response:', xhr.responseText);

        hideLoadingOverlay();
        closeDeleteModal();

        var errorMessage = 'An error occurred while deleting the RFQ.';
        if (status === 'timeout') {
          errorMessage = 'Request timed out. Please check your connection and try again.';
        } else if (xhr.status === 404) {
          errorMessage = 'RFQ not found. It may have already been deleted.';
        } else if (xhr.status === 500) {
          errorMessage = 'Server error occurred. Please contact support.';
        }

        showNotification('error', '? ' + errorMessage);

        // Re-enable buttons
        $deleteBtn.prop('disabled', false).html('<i class="fa fa-trash"></i> Yes, Delete RFQ');
        $cancelBtn.prop('disabled', false);
      }
    });
  });

  // ========================================
  // HELPER FUNCTIONS
  // ========================================

  function showLoadingOverlay(message) {
    const overlay = $('<div id="rfq-loading-overlay" style="' +
      'position: fixed; top: 0; left: 0; width: 100%; height: 100%; ' +
      'background: rgba(0, 0, 0, 0.7); z-index: 10001; ' +
      'display: flex; align-items: center; justify-content: center;">' +
      '<div style="background: white; padding: 30px 50px; border-radius: 12px; text-align: center; box-shadow: 0 10px 40px rgba(0,0,0,0.3);">' +
      '<i class="fa fa-spinner fa-spin" style="font-size: 40px; color: #3498db; margin-bottom: 15px;"></i>' +
      '<p style="margin: 0; font-size: 16px; color: #333; font-weight: 500;">' + message + '</p>' +
      '</div></div>');

    $('body').append(overlay);
  }

  function hideLoadingOverlay() {
    $('#rfq-loading-overlay').fadeOut(300, function () {
      $(this).remove();
    });
  }

  function showNotification(type, message) {
    const bgColor = type === 'success' ? '#27ae60' : '#e74c3c';
    const icon = type === 'success' ? 'check-circle' : 'exclamation-circle';

    const notification = $('<div class="rfq-notification">')
      .css({
        'position': 'fixed',
        'top': '20px',
        'right': '20px',
        'z-index': 10002,
        'background': bgColor,
        'color': 'white',
        'padding': '16px 24px',
        'border-radius': '8px',
        'box-shadow': '0 6px 20px rgba(0,0,0,0.3)',
        'display': 'flex',
        'align-items': 'center',
        'gap': '12px',
        'font-size': '15px',
        'font-weight': '500',
        'min-width': '300px',
        'animation': 'slideInRight 0.3s ease-out'
      })
      .html('<i class="fa fa-' + icon + '" style="font-size: 22px;"></i>' +
        '<span>' + message + '</span>');

    $('body').append(notification);

    // Auto-remove after 5 seconds
    setTimeout(function () {
      notification.fadeOut(400, function () {
        $(this).remove();
      });
    }, 5000);
  }

  // Add CSS animation for notification
  if (!$('#rfq-notification-styles').length) {
    $('<style id="rfq-notification-styles">' +
      '@@keyframes slideInRight {' +
      '  from { transform: translateX(400px); opacity: 0; }' +
      '  to { transform: translateX(0); opacity: 1; }' +
      '}' +
      '</style>').appendTo('head');
  }
});
