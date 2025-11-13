/*
$(document).ready(function () {
  //Elias get saved rfq on login
  // ========================================
  // AUTO-LOAD SAVED RFQ ON PAGE LOAD
  // ========================================
  (async function loadSavedRfqOnPageLoad() {
    try {
      // Check if RFQ was just deleted - don't reload it
      if (window.rfqDeleted === true) {
        console.log('ℹ️ RFQ was deleted - skipping auto-load');
        return;
      }

      console.log('🔄 Checking for saved RFQ...');

      const response = await fetch('/RFQCart/GetSavedRfq', {
        method: 'GET',
        credentials: 'same-origin',
        headers: {
          'Content-Type': 'application/json'
        }
      });

      if (!response.ok) {
        console.warn('⚠️ Failed to check for saved RFQ:', response.status);
        return;
      }

      const result = await response.json();
      console.log('📦 Saved RFQ check result:', result);

      if (result.success && result.hasSavedRfq && result.rfq) {
        console.log('✅ Saved RFQ found! Loading data...', result.rfq);

        // Show notification to user
        const rfqNumber = result.rfq.rfqNumber || 'Unknown';
        const message = `Loading your saved RFQ: ${rfqNumber}`;
        console.log('📢 Notification:', message);

        // Populate form fields with saved RFQ data
        await populateRfqForm(result.rfq, result.preferentialGoals || []);

        // Show success message
        showNotification('success', `Saved RFQ loaded: ${rfqNumber}`);

        // Show Edit and Delete buttons since we have a saved RFQ
        $('#delete-rfq-button').show();
      } else {
        console.log('ℹ️ No saved RFQ found. User can create a new one.');

        // Hide Edit and Delete buttons
        $('#edit-rfq-button').hide();
        $('#delete-rfq-button').hide();
      }
    } catch (error) {
      console.error('❌ Error loading saved RFQ:', error);
    }
  })();

  // ========================================
  // POPULATE RFQ FORM WITH SAVED DATA
  // ========================================
  async function populateRfqForm(rfqData, preferentialGoals) {
    console.log('📝 Populating RFQ form with saved data...');

    // Populate checkout attributes
    if (rfqData.approvedBudget) {
      const budgetInput = $('input[name="ApprovedBudget"]');
      if (budgetInput.length) {
        budgetInput.val(rfqData.approvedBudget).trigger('change');
        console.log('✅ Set ApprovedBudget:', rfqData.approvedBudget);
      }
    }

    if (rfqData.rfqDescription) {
      const descInput = $('textarea[name="RFQDescription"], input[name="RFQDescription"]');
      if (descInput.length) {
        descInput.val(rfqData.rfqDescription).trigger('change');
        console.log('✅ Set RFQDescription');
      }
    }

    if (rfqData.validPeriod) {
      const validPeriodSelect = $('select[name="ValidPeriod"]');
      if (validPeriodSelect.length) {
        validPeriodSelect.val(rfqData.validPeriod).trigger('change');
        console.log('✅ Set ValidPeriod:', rfqData.validPeriod);
      }
    }

    if (rfqData.supplierProvince) {
      const provinceSelect = $('select[name="SupplierProvince"]');
      if (provinceSelect.length) {
        provinceSelect.val(rfqData.supplierProvince).trigger('change');
        console.log('✅ Set SupplierProvince:', rfqData.supplierProvince);
      }
    }

    if (rfqData.briefingSession) {
      const briefingRadio = $(`input[name="BriefingSession_radio"][value="${rfqData.briefingSession}"]`);
      if (briefingRadio.length) {
        briefingRadio.prop('checked', true).trigger('change');
        console.log('✅ Set BriefingSession:', rfqData.briefingSession);
      }
    }

    if (rfqData.publicationDate) {
      const pubDateInput = $('input[name="PublicationDate"]');
      if (pubDateInput.length) {
        pubDateInput.val(rfqData.publicationDate).trigger('change');
        console.log('✅ Set PublicationDate:', rfqData.publicationDate);
      }
    }

    if (rfqData.closingDate) {
      const closingDateInput = $('input[name="ClosingDate"]');
      if (closingDateInput.length) {
        closingDateInput.val(rfqData.closingDate).trigger('change');
        console.log('✅ Set ClosingDate:', rfqData.closingDate);
      }
    }

    // Populate preferential goals if they exist
    if (preferentialGoals && preferentialGoals.length > 0) {
      console.log(`📊 Loading ${preferentialGoals.length} preferential goals...`);
      await populatePreferentialGoals(preferentialGoals);
    } else {
      console.log('ℹ️ No preferential goals to load');
    }

    console.log('✅ RFQ form populated successfully');
  }

  // ========================================
  // POPULATE PREFERENTIAL GOALS
  // ========================================
  async function populatePreferentialGoals(goals) {
    // Wait for preferential goals component to be ready
    await waitForElement('#preferential-goals-tbody');

    const tbody = document.getElementById('preferential-goals-tbody');
    if (!tbody) {
      console.warn('⚠️ Preferential goals table not found');
      return;
    }

    // Clear existing draft goals
    const existingRows = tbody.querySelectorAll('.preferential-goal-row');
    existingRows.forEach(row => row.remove());

    // Set flag to prevent draft loading
    window.skipPreferentialGoalsDraftLoad = true;

    // Populate each goal
    for (const goal of goals) {
      console.log('📝 Loading goal:', goal);

      // Trigger add goal button
      const addButton = document.querySelector('.add-preferential-goal-button');
      if (addButton) {
        addButton.click();

        // Wait for row to be added
        await new Promise(resolve => setTimeout(resolve, 100));

        // Get the last added row
        const rows = tbody.querySelectorAll('.preferential-goal-row');
        const newRow = rows[rows.length - 1];

        if (newRow) {
          // Populate goal fields
          const goalDropdown = newRow.querySelector('.goal-dropdown');
          const percentageInput = newRow.querySelector('.percentage-input');
          const pointInput = newRow.querySelector('.point-input');
          const documentsInput = newRow.querySelector('.required-documents-input');

          if (goalDropdown && goal.preferentialGoal) {
            goalDropdown.value = goal.preferentialGoal;
            $(goalDropdown).trigger('change');
          }

          if (percentageInput && goal.percentage) {
            percentageInput.value = goal.percentage;
            $(percentageInput).trigger('change');
          }

          if (pointInput && goal.points) {
            pointInput.value = goal.points;
            $(pointInput).trigger('change');
          }

          if (documentsInput && goal.requiredDocuments) {
            documentsInput.value = goal.requiredDocuments;
            $(documentsInput).trigger('change');
          }

          console.log('✅ Goal loaded:', goal.preferentialGoal);
        }
      }
    }

    console.log(`✅ Loaded ${goals.length} preferential goals`);
  }

  function waitForElement(selector, timeout = 5000) {
    return new Promise((resolve, reject) => {
      const element = document.querySelector(selector);
      if (element) {
        resolve(element);
        return;
      }

      const observer = new MutationObserver(() => {
        const element = document.querySelector(selector);
        if (element) {
          observer.disconnect();
          resolve(element);
        }
      });

      observer.observe(document.body, {
        childList: true,
        subtree: true
      });

      setTimeout(() => {
        observer.disconnect();
        reject(new Error(`Element ${selector} not found within ${timeout}ms`));
      }, timeout);
    });
  }

  function showNotification(type, message) {
    if (typeof displayAjaxLoading === 'function') {
      displayAjaxLoading(false);
    }

    const notification = $('<div>')
      .addClass(`alert alert-${type === 'success' ? 'success' : 'warning'}`)
      .css({
        'position': 'fixed',
        'top': '20px',
        'right': '20px',
        'z-index': '9999',
        'padding': '15px 20px',
        'border-radius': '4px',
        'box-shadow': '0 2px 5px rgba(0,0,0,0.2)'
      })
      .text(message);

    $('body').append(notification);

    setTimeout(() => {
      notification.fadeOut(() => notification.remove());
    }, 5000);
  }

  // ========================================
  // ENHANCED VALIDATION WITH FIELD-LEVEL ERRORS
  // ========================================
  $(document).on('click', '#validate', function (e) {
    e.preventDefault();

    var $checkoutButton = $(this);
    var $form = $checkoutButton.closest('form');

    $checkoutButton.prop('disabled', true).text('Validating...');

    // Clear previous errors
    if (typeof FieldValidation !== 'undefined') {
      FieldValidation.clearAllErrors();
    }

    var formData = new FormData();

    $form.find('input, select, textarea').each(function () {
      var $input = $(this);
      var name = $input.attr('name');
      var value = $input.val();

      if (name && value !== null && value !== undefined) {
        if ($input.attr('type') === 'radio' || $input.attr('type') === 'checkbox') {
          if ($input.is(':checked')) {
            formData.append(name, value);
          }
        } else {
          formData.append(name, value);
        }
      }
    });

    $.ajax({
      url: '/RFQCart/ValidateAllCheckoutData',
      type: 'POST',
      data: formData,
      processData: false,
      contentType: false,
      success: function (response) {
        console.log('🔍 Validation response:', response);

        if (response.success || response.isValid) {
          console.log('✅ All validations passed - proceeding to publish');
          $checkoutButton.prop('disabled', false).text('Publish');

          // TODO: Proceed with publish/checkout logic
          alert('✅ Validation passed! Ready to publish RFQ.');
        } else {
          console.warn('❌ Validation failed:', response);

          // Use field validation system to display errors
          if (typeof FieldValidation !== 'undefined') {
            FieldValidation.displayValidationResults(response);
          } else {
            // Fallback to basic error display
            displayValidationErrors(response.errors || [response.message || 'Validation failed']);
          }

          $checkoutButton.prop('disabled', false).text('Publish');
        }
      },
      error: function (xhr, status, error) {
        console.error('❌ Validation request failed:', error);
        alert('An error occurred during validation. Please try again.');
        $checkoutButton.prop('disabled', false).text('Publish');
      }
    });

    return false;
  });

  // Fallback error display function (if FieldValidation not loaded)
  function displayValidationErrors(errors) {
    var errorHtml = '<div class="alert alert-danger"><h4 style="margin-top: 0;">❌ Please correct the following errors:</h4><ul style="margin-bottom: 0;">';

    if (Array.isArray(errors)) {
      errors.forEach(function (error) {
        errorHtml += '<li>' + error + '</li>';
      });
    } else {
      errorHtml += '<li>' + errors + '</li>';
    }

    errorHtml += '</ul></div>';

    var $errorContainer = $('#validation-errors');
    $errorContainer.html(errorHtml).show();

    setTimeout(function () {
      if ($errorContainer.length > 0 && $errorContainer.offset()) {
        $('html, body').animate({
          scrollTop: $errorContainer.offset().top - 100
        }, 500);
      }
    }, 100);
  }

  console.log('✅ Enhanced field-level validation system ready');
});
*/