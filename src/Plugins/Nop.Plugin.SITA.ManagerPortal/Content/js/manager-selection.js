/**
 * Manager Selection JavaScript
 * Minimal client-side interactions for manager selection component
 */
(function($) {
    'use strict';

    var ManagerSelection = {
        
        /**
         * Initialize manager selection functionality
         */
        init: function() {
            this.initSelectionHandlers();
            this.initDepartmentFiltering();
        },

        /**
         * Initialize selection handlers
         */
        initSelectionHandlers: function() {
            // Handle manager selection change
            $('input[name="SelectedManagerId"]').on('change', function() {
                var selectedId = $(this).val();
                var selectedName = $(this).data('manager-name');
                
                if (selectedId && selectedId !== '0') {
                    console.log('Manager selected:', selectedName, 'ID:', selectedId);
                    $('.manager-selection-info').html('<i class="fas fa-check-circle text-success"></i> Selected: ' + selectedName);
                } else {
                    $('.manager-selection-info').html('<i class="fas fa-info-circle text-info"></i> No manager selected (optional)');
                }
            });

            // Handle department change for filtering
            $('#Company, #Department').on('change', function() {
                var department = $(this).val();
                if (department) {
                    ManagerSelection.loadManagersForDepartment(department);
                }
            });
        },

        /**
         * Initialize department-based filtering
         */
        initDepartmentFiltering: function() {
            // Show/hide manager selection based on department
            var departmentField = $('#Company, #Department');
            if (departmentField.length) {
                departmentField.on('input change', function() {
                    var department = $(this).val();
                    var managerContainer = $('.manager-selection-container');
                    
                    if (department && department.trim() !== '') {
                        managerContainer.show();
                    } else {
                        managerContainer.hide();
                        $('input[name="SelectedManagerId"]').prop('checked', false);
                    }
                });
            }
        },

        /**
         * Load managers for a specific department
         */
        loadManagersForDepartment: function(department) {
            // This would typically make an AJAX call to get managers
            // For now, we'll just show a loading message
            $('.manager-selection-container .manager-options').html(
                '<div class="text-center"><i class="fas fa-spinner fa-spin"></i> Loading managers for ' + department + '...</div>'
            );
            
            // In a real implementation, you would make an AJAX call here
            // $.post('/ManagerPortal/GetManagersForDepartment', { department: department })
            //   .done(function(data) { /* update UI with managers */ });
        }
    };

    // Initialize when document is ready
    $(document).ready(function() {
        ManagerSelection.init();
    });

})(jQuery);