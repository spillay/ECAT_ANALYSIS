/**
 * RFQ Management JavaScript
 * Handles saving RFQ data from the shopping cart
 */

(function () {
  'use strict';

    let savedRfqId = null;
    let isEditMode = false;

    // Wait for DOM to be ready
    document.addEventListener('DOMContentLoaded', function () {
      console.log('?? RFQ Management: Initializing...');
        
   // CRITICAL FIX: Wrap initialization in try-catch to prevent other errors from breaking this script
        try {
     initializeRFQManagement();
        } catch (error) {
    console.error('? Error during RFQ management initialization:', error);
    }
        
      // Check for saved RFQ on page load (also wrapped)
        try {
       checkForSavedRfq();
        } catch (error) {
          console.error('? Error checking for saved RFQ:', error);
   }
    });

    /**
     * Initialize RFQ Management functionality
     */
  function initializeRFQManagement() {
        // Use correct button IDs from HTML
        const saveButton = document.getElementById('save-rfq');
    const editButton = document.getElementById('edit-rfq-button');

        console.log('?? Looking for buttons:', {
         saveButton: saveButton ? 'Found' : 'Not Found',
   editButton: editButton ? 'Found' : 'Not Found'
        });

        if (saveButton) {
        console.log('? Save button found, attaching handler');
   saveButton.addEventListener('click', handleSaveRFQ);
  } else {
          console.warn('?? Save button not found with id="save-rfq"');
  }

    if (editButton) {
   console.log('? Edit button found, attaching handler');
    editButton.addEventListener('click', handleEditRFQ);
   } else {
     console.log('?? Edit button not found (normal on initial load)');
        }
    }

    /**
     * Check for saved RFQ when page loads
     */
    async function checkForSavedRfq() {
     try {
     console.log('?? Checking for saved RFQ...');
        const response = await fetch('/RFQCart/GetSavedRfq', {
        method: 'GET',
         headers: {
     'X-Requested-With': 'XMLHttpRequest'
      }
  });

     if (!response.ok) {
         console.warn('?? Failed to check for saved RFQ:', response.status);
   return;
   }

            const result = await response.json();
 console.log('?? GetSavedRfq response:', result);

 if (result.success && result.hasSavedRfq) {
          console.log('? Found saved RFQ:', result.rfq);
  savedRfqId = result.rfq.id;

     // Prepopulate form fields
  prepopulateFormFields(result.rfq);

   // Prepopulate preferential goals if they exist
      if (result.preferentialGoals && result.preferentialGoals.length > 0) {
prepopulatePreferentialGoals(result.preferentialGoals);
    }

       // Make fields readonly
   makeFieldsReadonly();

         // Switch to Edit button
 switchToEditMode();

       // Show notification
             showNotification(`Loaded saved RFQ: ${result.rfq.rfqNumber}`, 'info');
   } else {
            console.log('?? No saved RFQ found for current customer');
          }
        } catch (error) {
            console.error('? Error checking for saved RFQ:', error);
     }
    }

    /**
* Prepopulate form fields with saved data
     */
    function prepopulateFormFields(rfqData) {
      console.log('?? Prepopulating form fields with:', rfqData);

    // Approved Budget
        const budgetInput = document.querySelector('input[name="ApprovedBudget"]');
   if (budgetInput && rfqData.approvedBudget) {
      budgetInput.value = rfqData.approvedBudget;
          console.log('? Set ApprovedBudget:', rfqData.approvedBudget);
        }

        // RFQ Description
    const descriptionInput = document.querySelector('textarea[name="RFQDescription"]');
     if (descriptionInput && rfqData.rfqDescription) {
            descriptionInput.value = rfqData.rfqDescription;
 console.log('? Set RFQDescription');
   }

   // Validity Period (dropdown)
    const validitySelect = document.querySelector('select[name="ValidPeriod"]');
        if (validitySelect && rfqData.validPeriod) {
    validitySelect.value = rfqData.validPeriod;
      console.log('? Set ValidPeriod:', rfqData.validPeriod);
        }

   // Supplier Province (dropdown)
        const provinceSelect = document.querySelector('select[name="SupplierProvince"]');
        if (provinceSelect && rfqData.supplierProvince) {
    provinceSelect.value = rfqData.supplierProvince;
       console.log('? Set SupplierProvince:', rfqData.supplierProvince);
     }

        // Briefing Session (radio buttons)
      if (rfqData.briefingSession) {
    const briefingRadio = document.querySelector(`input[name="BriefingSession"][value="${rfqData.briefingSession}"]`);
       if (briefingRadio) {
 briefingRadio.checked = true;
   console.log('? Set BriefingSession:', rfqData.briefingSession);
    }
        }

     // Publication Date
        if (rfqData.publicationDate) {
            const pubDateInput = document.querySelector('input[name="PublicationDate"]');
    if (pubDateInput) {
        pubDateInput.value = rfqData.publicationDate;
      console.log('? Set PublicationDate');
       }
  }

     // Closing Date
        if (rfqData.closingDate) {
  const closeDateInput = document.querySelector('input[name="ClosingDate"]');
   if (closeDateInput) {
        closeDateInput.value = rfqData.closingDate;
      console.log('? Set ClosingDate');
   }
      }

        // Special Condition
        const specialCondInput = document.querySelector('textarea[name="SpecialCondition"]');
        if (specialCondInput && rfqData.specialCondition) {
            specialCondInput.value = rfqData.specialCondition;
            console.log('? Set SpecialCondition');
        }

    console.log('? Form fields prepopulated successfully');
    }

    /**
  * Prepopulate preferential goals table
  */
 function prepopulatePreferentialGoals(goalsData) {
        try {
  console.log('?? Prepopulating preferential goals:', goalsData);

   // Store in localStorage ONLY for temporary UI state during current session
            // This is NOT the source of truth - database is
    // Used only for: UI interactions before save, undo functionality
   localStorage.setItem('preferentialGoals', JSON.stringify(goalsData));

// Populate the UI table with data from server (database)
    const goalsTable = document.querySelector('.preferential-goals-table tbody');
  if (goalsTable) {
          // Clear existing rows except "no goals" message
     const existingRows = goalsTable.querySelectorAll('tr:not(.no-goals-row)');
 existingRows.forEach(row => row.remove());

          // Add each goal as a row using SERVER data
    goalsData.forEach((goal, index) => {
             const row = document.createElement('tr');
     row.setAttribute('data-goal-id', goal.id); // Store database ID
    row.innerHTML = `
        <td>${index + 1}</td>
    <td>${goal.preferentialGoal || ''}</td>
    <td>${goal.percentage || 0}%</td>
<td class="calculated-points">${goal.points || 0}</td>
         <td>${goal.requiredDocuments || ''}</td>
      `;
      goalsTable.appendChild(row);
  });

         // Hide "no goals" message
  const noGoalsRow = goalsTable.querySelector('.no-goals-row');
         if (noGoalsRow) {
     noGoalsRow.style.display = 'none';
       }
            }

      console.log('? Preferential goals prepopulated from DATABASE:', goalsData.length);
  } catch (error) {
 console.error('? Error prepopulating preferential goals:', error);
   }
    }

    /**
     * Make all form fields readonly
     */
    function makeFieldsReadonly() {
     console.log('?? Making form fields readonly...');
        const form = document.getElementById('shopping-cart-form');
        if (!form) {
   console.warn('?? Form not found with id="shopping-cart-form"');
            return;
        }

    // Make text inputs readonly
form.querySelectorAll('input[type="text"], input[type="number"], input[type="date"], input[type="datetime-local"], textarea').forEach(input => {
input.setAttribute('readonly', 'readonly');
         input.classList.add('readonly-field');
   });

      // Disable dropdowns
        form.querySelectorAll('select').forEach(select => {
     select.setAttribute('disabled', 'disabled');
  select.classList.add('readonly-field');
        });

  // Disable radio buttons and checkboxes
    form.querySelectorAll('input[type="radio"], input[type="checkbox"]').forEach(input => {
  input.setAttribute('disabled', 'disabled');
        });

// Disable preferential goals controls
 const goalsSection = document.querySelector('.preferential-goals-section');
        if (goalsSection) {
       goalsSection.querySelectorAll('button, input, select, textarea').forEach(element => {
              element.setAttribute('disabled', 'disabled');
 });
        }

        console.log('? Form fields set to readonly');
  }

  /**
     * Make all form fields editable
     */
    function makeFieldsEditable() {
        console.log('?? Making form fields editable...');
    const form = document.getElementById('shopping-cart-form');
        if (!form) return;

 // Remove readonly from text inputs
        form.querySelectorAll('input[type="text"], input[type="number"], input[type="date"], input[type="datetime-local"], textarea').forEach(input => {
    input.removeAttribute('readonly');
    input.classList.remove('readonly-field');
        });

        // Enable dropdowns
     form.querySelectorAll('select').forEach(select => {
  select.removeAttribute('disabled');
      select.classList.remove('readonly-field');
        });

    // Enable radio buttons and checkboxes
   form.querySelectorAll('input[type="radio"], input[type="checkbox"]').forEach(input => {
    input.removeAttribute('disabled');
});

 // Enable preferential goals controls
    const goalsSection = document.querySelector('.preferential-goals-section');
        if (goalsSection) {
            goalsSection.querySelectorAll('button, input, select, textarea').forEach(element => {
           element.removeAttribute('disabled');
      });
      }

     console.log('? Form fields set to editable');
    }

  /**
* Switch from Save button to Edit button
 */
    function switchToEditMode() {
        console.log('?? Switching to Edit mode...');
  const saveButton = document.getElementById('save-rfq');
        const editButton = document.getElementById('edit-rfq-button');

        if (saveButton) {
  saveButton.style.display = 'none';
            console.log('? Save button hidden');
  }

        if (editButton) {
   editButton.style.display = 'inline-block';
    console.log('? Edit button shown');
   } else {
       console.log('?? Edit button not found, creating new one');
    // Create Edit button if it doesn't exist
            const newEditButton = document.createElement('button');
            newEditButton.id = 'edit-rfq-button';
         newEditButton.type = 'button';
     newEditButton.className = 'button-2 edit-rfq-button';
      newEditButton.innerHTML = '<i class="fa fa-edit"></i> Edit';
      newEditButton.addEventListener('click', handleEditRFQ);

            if (saveButton && saveButton.parentElement) {
       saveButton.parentElement.insertBefore(newEditButton, saveButton);
     console.log('? Edit button created and inserted');
     }
        }

      isEditMode = true;
    }

    /**
     * Switch from Edit button to Save button
     */
 function switchToSaveMode() {
     console.log('?? Switching to Save/Update mode...');
      const saveButton = document.getElementById('save-rfq');
        const editButton = document.getElementById('edit-rfq-button');

    if (editButton) {
        editButton.style.display = 'none';
  console.log('? Edit button hidden');
        }

     if (saveButton) {
      saveButton.style.display = 'inline-block';
   saveButton.innerHTML = '<i class="fa fa-save"></i> Update RFQ';
        console.log('? Save button shown as "Update RFQ"');
   }

        isEditMode = false;
    }

    /**
  * Handle Save RFQ button click
     */
    async function handleSaveRFQ(event) {
        event.preventDefault(); // Prevent default form submission
        console.log('?? Save RFQ button clicked');

  const button = event.currentTarget;
  const form = document.getElementById('shopping-cart-form');

   if (!form) {
    showNotification('Form not found', 'error');
   return false;
        }

  // Add visual feedback
        button.classList.add('loading');
  button.disabled = true;
        const originalHTML = button.innerHTML;
   button.innerHTML = '<i class="fa fa-spinner fa-spin"></i> Saving...';

        try {
       // Validate that cart has items
  const cartRows = document.querySelectorAll('.cart tbody tr');
     if (cartRows.length === 0) {
   showNotification('Cart is empty. Please add items before saving.', 'warning');
            button.classList.remove('loading');
         button.disabled = false;
       button.innerHTML = originalHTML;
     return false;
 }

   // Collect form data
            const formData = new FormData(form);
         
 // Add the save-rfq button value so the server knows which action to perform
      formData.append('save-rfq', 'save-rfq');

  console.log('?? Sending RFQ data to server...');
            showNotification('Saving RFQ...', 'info');

         // Send AJAX request
    const response = await fetch(form.action, {
      method: 'POST',
    body: formData,
        headers: {
   'X-Requested-With': 'XMLHttpRequest'
          }
      });

  if (!response.ok) {
   throw new Error(`Server error: ${response.status}`);
     }

   const result = await response.json();
        console.log('?? Save response:', result);
  
   if (result.success) {
         handleSaveSuccess(result);
  } else {
    throw new Error(result.message || 'Failed to save RFQ');
     }

    } catch (error) {
         console.error('? Error saving RFQ:', error);
          showNotification(error.message, 'error');
    } finally {
  // Restore button state
      button.classList.remove('loading');
 button.disabled = false;
    button.innerHTML = originalHTML;
    }
  }

    /**
   * Handle successful RFQ save
     */
    function handleSaveSuccess(result) {
 console.log('? RFQ saved successfully:', result);

 // Store the RFQ ID if provided
   if (result.rfqId) {
   savedRfqId = result.rfqId;
  }

        // Show success notification
        const message = result.message || 
    (result.rfqNumber ? `RFQ saved successfully: ${result.rfqNumber}` : 'RFQ saved successfully');
        showNotification(message, 'success');

        // Make all fields readonly
        makeFieldsReadonly();

        // Switch from Save to Edit button
        switchToEditMode();
    }

    /**
 * Handle Edit RFQ button click
     */
    function handleEditRFQ(event) {
        event.preventDefault();
        console.log('?? Edit RFQ button clicked');

      try {
       // Make fields editable
    makeFieldsEditable();

  // Switch to Save mode (Update button)
 switchToSaveMode();

  showNotification('You can now edit the RFQ. Click "Update RFQ" to save your changes.', 'info');
        } catch (error) {
         console.error('? Error enabling edit mode:', error);
 showNotification('Error enabling edit mode', 'error');
        }
    }

    /**
     * Show notification to user
     * @param {string} message Notification message
     * @param {string} type Notification type (success, error, warning, info)
     */
    function showNotification(message, type = 'info') {
     console.log(`?? Notification [${type}]:`, message);

 // Check if nopCommerce notification system exists
        if (window.displayBarNotification) {
     window.displayBarNotification(message, type, 5000);
          return;
 }

    // Fallback: Create custom notification
        const notification = document.createElement('div');
 notification.className = `rfq-notification rfq-notification-${type}`;
   notification.textContent = message;
        notification.style.cssText = `
       position: fixed;
    top: 20px;
    right: 20px;
            padding: 15px 20px;
       background-color: ${getNotificationColor(type)};
        color: white;
      border-radius: 4px;
    box-shadow: 0 4px 8px rgba(0,0,0,0.2);
  z-index: 10000;
     animation: slideIn 0.3s ease-out;
        `;

        document.body.appendChild(notification);

   // Auto remove after 5 seconds
   setTimeout(() => {
     notification.style.animation = 'slideOut 0.3s ease-out';
     setTimeout(() => notification.remove(), 300);
      }, 5000);
  }

    /**
     * Get notification background color based on type
     * @param {string} type Notification type
  * @returns {string} Color code
 */
    function getNotificationColor(type) {
        const colors = {
       success: '#28a745',
         error: '#dc3545',
    warning: '#ffc107',
    info: '#17a2b8'
 };
        return colors[type] || colors.info;
    }

    // Add CSS animations and styles if they don't exist
    if (!document.querySelector('#rfq-notification-styles')) {
      const style = document.createElement('style');
     style.id = 'rfq-notification-styles';
        style.textContent = `
         @keyframes slideIn {
      from {
    transform: translateX(400px);
      opacity: 0;
       }
           to {
  transform: translateX(0);
    opacity: 1;
    }
         }
   @keyframes slideOut {
       from {
  transform: translateX(0);
       opacity: 1;
}
     to {
   transform: translateX(400px);
opacity: 0;
  }
 }
      .readonly-field {
   background-color: #f5f5f5 !important;
        cursor: not-allowed !important;
        }
         .edit-rfq-button {
    display: none;
  }
       .loading {
    opacity: 0.6;
  pointer-events: none;
 }
        `;
    document.head.appendChild(style);
    }

    console.log('? RFQ Management script loaded successfully');

})();
