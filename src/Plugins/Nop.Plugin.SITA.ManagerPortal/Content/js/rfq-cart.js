/**
 * RFQ Cart JavaScript
 * Minimal client-side interactions for RFQ cart functionality
 */
(function($) {
    'use strict';

    var RFQCart = {
        
        /**
         * Initialize RFQ cart functionality
         */
        init: function() {
            this.initButtonHandlers();
            this.initValidation();
        },

        /**
         * Initialize button click handlers
         */
        initButtonHandlers: function() {
            // Submit for approval confirmation
            $('.rfq-action-btn[data-action="submit-for-approval"]').on('click', function(e) {
                var hasManager = $(this).data('has-manager');
                
                if (!hasManager) {
                    alert('You must have an assigned manager before submitting an RFQ for approval. Please update your profile to select a manager.');
                    e.preventDefault();
                    return false;
                }
                
                if (!confirm('Are you sure you want to submit this RFQ for manager approval? You will not be able to edit it after submission.')) {
                    e.preventDefault();
                    return false;
                }
            });

            // Publish RFQ confirmation
            $('.rfq-action-btn[data-action="publish"]').on('click', function(e) {
                if (!confirm('Are you sure you want to publish this RFQ? It will become visible to suppliers immediately.')) {
                    e.preventDefault();
                    return false;
                }
            });

            // Edit mode warning
            $('.rfq-action-btn[data-action="edit"]').on('click', function(e) {
                var message = 'You are about to edit this RFQ. Any changes will need to be re-approved by your manager.';
                if (!confirm(message)) {
                    e.preventDefault();
                    return false;
                }
            });
        },

        /**
         * Initialize form validation
         */
        initValidation: function() {
            // Validate publication date
            $('#PublicationDate').on('change', function() {
                var selectedDate = new Date($(this).val());
                var today = new Date();
                today.setHours(0, 0, 0, 0);
                
                if (selectedDate < today) {
                    alert('Publication date cannot be in the past.');
                    $(this).val('');
                }
            });

            // Validate closing date
            $('#ClosingDate').on('change', function() {
                var closingDate = new Date($(this).val());
                var publicationDate = new Date($('#PublicationDate').val());
                
                if (publicationDate && closingDate <= publicationDate) {
                    alert('Closing date must be after the publication date.');
                    $(this).val('');
                }
            });
        }
    };

    // Initialize when document is ready
    $(document).ready(function() {
        RFQCart.init();
    });

})(jQuery);