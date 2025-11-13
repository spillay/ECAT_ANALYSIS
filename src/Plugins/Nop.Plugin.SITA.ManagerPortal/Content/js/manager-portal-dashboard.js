/**
 * Manager Portal Dashboard JavaScript
 * Minimal client-side interactions for the manager dashboard
 */
(function($) {
    'use strict';

    var ManagerPortalDashboard = {
        
        /**
         * Initialize dashboard functionality
         */
        init: function() {
            this.initConfirmations();
            this.initFilterHandlers();
            this.initDatePickers();
        },

        /**
         * Initialize confirmation dialogs for actions
         */
        initConfirmations: function() {
            // Approve RFQ confirmation
            $('.btn-approve-rfq').on('click', function(e) {
                var rfqId = $(this).data('rfq-id');
                var rfqTitle = $(this).data('rfq-title') || 'this RFQ';
                
                if (!confirm('Are you sure you want to approve ' + rfqTitle + '? This action cannot be undone.')) {
                    e.preventDefault();
                    return false;
                }
            });

            // Reject RFQ - show rejection form
            $('.btn-reject-rfq').on('click', function(e) {
                e.preventDefault();
                var rfqId = $(this).data('rfq-id');
                $('#rejectRfqId').val(rfqId);
                $('#rejectModal').modal('show');
            });

            // Bulk approve confirmation
            $('.btn-bulk-approve').on('click', function(e) {
                var selectedCount = $('.rfq-checkbox:checked').length;
                if (selectedCount === 0) {
                    alert('Please select at least one RFQ to approve.');
                    e.preventDefault();
                    return false;
                }
                
                if (!confirm('Are you sure you want to approve ' + selectedCount + ' RFQ(s)? This action cannot be undone.')) {
                    e.preventDefault();
                    return false;
                }
            });
        },

        /**
         * Initialize filter handlers
         */
        initFilterHandlers: function() {
            // Auto-submit form when filters change
            $('#StatusFilter, #BuyerFilter, #DepartmentFilter').on('change', function() {
                $('#filterForm').submit();
            });

            // Clear filters button
            $('.btn-clear-filters').on('click', function(e) {
                e.preventDefault();
                $('#StatusFilter').val('');
                $('#BuyerFilter').val('');
                $('#DepartmentFilter').val('');
                $('#DateFromFilter').val('');
                $('#DateToFilter').val('');
                $('#filterForm').submit();
            });

            // Select all checkbox
            $('#selectAll').on('change', function() {
                $('.rfq-checkbox').prop('checked', $(this).is(':checked'));
            });
        },

        /**
         * Initialize date pickers with validation
         */
        initDatePickers: function() {
            // Date range validation
            $('#DateFromFilter, #DateToFilter').on('change', function() {
                var fromDate = new Date($('#DateFromFilter').val());
                var toDate = new Date($('#DateToFilter').val());
                
                if (fromDate && toDate && fromDate > toDate) {
                    alert('Start date cannot be later than end date.');
                    $(this).val('');
                }
            });
        }
    };

    // Initialize when document is ready
    $(document).ready(function() {
        ManagerPortalDashboard.init();
    });

})(jQuery);