console.log('fieldValidation.js loaded');

// ====================================================
// FIELD-LEVEL VALIDATION - USER-FRIENDLY ERROR DISPLAY
// ====================================================

/**
 * Field Validation Manager
 * Provides inline validation error display for form fields
 */
const FieldValidation = (function () {
    'use strict';

    // Configuration
const config = {
    errorClass: 'field-validation-error',
        fieldErrorClass: 'has-validation-error',
        errorMessageClass: 'validation-error-message',
        successClass: 'field-validation-success'
  };

    // Field name mapping to selectors
    const fieldMappings = {
      'ApprovedBudget': 'input[name="ApprovedBudget"]',
        'RFQDescription': 'textarea[name="RFQDescription"], input[name="RFQDescription"]',
     'ValidPeriod': 'select[name="ValidPeriod"]',
        'SupplierProvince': 'select[name="SupplierProvince"]',
        'BriefingSession': 'input[name="BriefingSession_radio"]',
     'PublicationDate': 'input[name="PublicationDate"]',
        'ClosingDate': 'input[name="ClosingDate"]',
        'PreferentialGoals': '#preferential-goals-section, .preferential-goals-container'
    };

    /**
     * Clear all validation errors from the form
     */
    function clearAllErrors() {
      console.log('?? Clearing all validation errors...');
        
     // Remove all error messages
        $('.' + config.errorMessageClass).remove();
        
        // Remove error classes from fields
        $('.' + config.fieldErrorClass).removeClass(config.fieldErrorClass);
      
        // Remove general error container
        $('#validation-errors').hide().empty();
        
        console.log('? All validation errors cleared');
    }

    /**
   * Display general validation errors at the top of the form
     * @param {Array<string>} errors - Array of error messages
     */
    function displayGeneralErrors(errors) {
      if (!errors || errors.length === 0) {
     return;
        }

        console.log('?? Displaying', errors.length, 'general validation errors');

   let errorHtml = '<div class="alert alert-danger validation-summary">';
        errorHtml += '<h4 style="margin-top: 0;">? Please correct the following errors:</h4>';
        errorHtml += '<ul style="margin-bottom: 0; padding-left: 20px;">';

        errors.forEach(function (error) {
            errorHtml += '<li>' + escapeHtml(error) + '</li>';
        });

        errorHtml += '</ul></div>';

      const $errorContainer = $('#validation-errors');
    if ($errorContainer.length) {
            $errorContainer.html(errorHtml).show();
 
            // Scroll to errors
 setTimeout(function () {
       $('html, body').animate({
    scrollTop: $errorContainer.offset().top - 100
       }, 500);
            }, 100);
        } else {
      // Create container if it doesn't exist
 const $newContainer = $('<div id="validation-errors" class="validation-errors">' + errorHtml + '</div>');
       $('.page-body').prepend($newContainer);

    setTimeout(function () {
                $('html, body').animate({
 scrollTop: $newContainer.offset().top - 100
      }, 500);
      }, 100);
        }
    }

    /**
     * Display field-specific validation errors
     * @param {Object} fieldErrors - Object with fieldName => errorMessage mapping
   */
    function displayFieldErrors(fieldErrors) {
        if (!fieldErrors || Object.keys(fieldErrors).length === 0) {
         return;
        }

        console.log('?? Displaying field-specific errors:', fieldErrors);

        let firstErrorField = null;

      Object.keys(fieldErrors).forEach(function (fieldName) {
   const errorMessage = fieldErrors[fieldName];
     const $field = findField(fieldName);

    if ($field && $field.length > 0) {
     displayFieldError($field, errorMessage, fieldName);
          
        if (!firstErrorField) {
   firstErrorField = $field;
     }
  } else {
       console.warn('?? Field not found for:', fieldName);
        }
        });

        // Scroll to first error field
        if (firstErrorField) {
      setTimeout(function () {
 scrollToField(firstErrorField);
      }, 100);
        }
    }

    /**
   * Find a form field by its field name
     * @param {string} fieldName - The field name to find
     * @returns {jQuery} - The jQuery object for the field
     */
    function findField(fieldName) {
        // Try direct mapping first
        if (fieldMappings[fieldName]) {
            const selector = fieldMappings[fieldName];
const $field = $(selector);
     if ($field.length > 0) {
            return $field;
    }
     }

        // Try by name attribute
        let $field = $('[name="' + fieldName + '"]');
        if ($field.length > 0) {
     return $field;
        }

        // Try by ID
        $field = $('#' + fieldName);
      if ($field.length > 0) {
            return $field;
        }

        // Try by class
$field = $('.' + fieldName.toLowerCase());
   if ($field.length > 0) {
 return $field;
   }

        console.warn('?? Could not find field for:', fieldName);
        return null;
    }

    /**
     * Display an error message for a specific field
 * @param {jQuery} $field - The jQuery object for the field
     * @param {string} errorMessage - The error message to display
     * @param {string} fieldName - The field name
     */
    function displayFieldError($field, errorMessage, fieldName) {
    console.log('? Adding error to field:', fieldName, '-', errorMessage);

 // Remove any existing error for this field
    removeFieldError($field);

        // Add error class to field
    $field.addClass(config.fieldErrorClass);

        // Create error message element
    const $errorElement = $('<span class="' + config.errorMessageClass + '" style="color: #d9534f; display: block; margin-top: 5px; font-size: 13px;">' +
            '<i class="fa fa-exclamation-circle"></i> ' + escapeHtml(errorMessage) +
       '</span>');

        // Insert error message after field (or its container)
      const $container = findFieldContainer($field);
   if ($container.length > 0) {
    $container.after($errorElement);
      } else {
            $field.after($errorElement);
        }

    // Add focus event to clear error when user starts typing
   $field.one('focus change', function () {
    removeFieldError($(this));
        });
    }

    /**
     * Find the container for a field (e.g., form-group, field-wrapper)
     * @param {jQuery} $field - The jQuery object for the field
     * @returns {jQuery} - The container element
     */
    function findFieldContainer($field) {
        // Try to find a common form container
    let $container = $field.closest('.form-group, .field-wrapper, .attribute-row, dt, .input-group');
 
     // For special cases like preferential goals
  if ($field.attr('id') === 'preferential-goals-section' || $field.hasClass('preferential-goals-container')) {
    return $field;
      }

   return $container;
    }

    /**
     * Remove validation error from a field
     * @param {jQuery} $field - The jQuery object for the field
     */
    function removeFieldError($field) {
   $field.removeClass(config.fieldErrorClass);
   $field.next('.' + config.errorMessageClass).remove();
      findFieldContainer($field).next('.' + config.errorMessageClass).remove();
    }

 /**
     * Scroll to a field with an error
     * @param {jQuery} $field - The jQuery object for the field
     */
    function scrollToField($field) {
        const offset = $field.offset();
        if (offset) {
            $('html, body').animate({
       scrollTop: offset.top - 150
   }, 500, function () {
        // Flash the field to draw attention
  $field.fadeOut(100).fadeIn(100).fadeOut(100).fadeIn(100);
  });
        }
    }

    /**
     * Mark a field as valid (remove errors, add success indicator if needed)
     * @param {string} fieldName - The field name
     */
    function markFieldAsValid(fieldName) {
     const $field = findField(fieldName);
        if ($field && $field.length > 0) {
        removeFieldError($field);
            // Optionally add success class
        // $field.addClass(config.successClass);
     }
    }

    /**
     * Escape HTML to prevent XSS
     * @param {string} text - The text to escape
     * @returns {string} - The escaped text
     */
    function escapeHtml(text) {
        const map = {
    '&': '&amp;',
        '<': '&lt;',
            '>': '&gt;',
         '"': '&quot;',
      "'": '&#039;'
        };
     return text.replace(/[&<>"']/g, function (m) { return map[m]; });
    }

    /**
     * Display validation results (both general and field-specific errors)
     * @param {Object} validationResult - The validation result object
     */
    function displayValidationResults(validationResult) {
     console.log('?? Processing validation results:', validationResult);

      // Clear previous errors
      clearAllErrors();

        // Check if validation failed
        if (!validationResult.success || validationResult.isValid === false) {
    // Display general errors
            if (validationResult.errors && validationResult.errors.length > 0) {
         displayGeneralErrors(validationResult.errors);
       } else if (validationResult.message) {
      displayGeneralErrors([validationResult.message]);
         }

            // Display field-specific errors
            if (validationResult.fieldErrors) {
     displayFieldErrors(validationResult.fieldErrors);
     }

   console.log('? Validation failed');
            return false;
      }

        console.log('? Validation passed');
        return true;
    }

    // Public API
    return {
     clearAllErrors: clearAllErrors,
  displayGeneralErrors: displayGeneralErrors,
        displayFieldErrors: displayFieldErrors,
        displayFieldError: displayFieldError,
        displayValidationResults: displayValidationResults,
        markFieldAsValid: markFieldAsValid,
      findField: findField
    };
})();

// Make globally available
window.FieldValidation = FieldValidation;

// Auto-wire validation on page load
$(document).ready(function () {
    console.log('? Field validation system ready');

  // Clear errors when user interacts with any form field
    $('input, select, textarea').on('focus', function () {
 const fieldName = $(this).attr('name');
        if (fieldName) {
          // Only remove the error for this specific field
            FieldValidation.findField(fieldName);
 $(this).removeClass('has-validation-error');
    $(this).next('.validation-error-message').fadeOut(200, function () {
              $(this).remove();
         });
        }
    });
});
