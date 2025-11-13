// Preferential Goals - Auto-save and Load Functionality with JSON Serialization
// This script integrates with the PreferentialGoalsService to save/load goals as JSON

(function() {
    'use strict';

    // API endpoints
    const API = {
 save: '/PreferentialGoalsApi/SavePreferentialGoals',
   load: '/PreferentialGoalsApi/LoadPreferentialGoals',
        clear: '/PreferentialGoalsApi/ClearPreferentialGoals'
    };

    // Serialize the current preferential goals table to model
    function serializePreferentialGoals() {
        const rows = [];
      const tbody = document.getElementById('preferential-goals-tbody');
      const goalRows = tbody.querySelectorAll('.preferential-goal-row');

 goalRows.forEach((row) => {
            const goalSelect = row.querySelector('.goal-dropdown');
          const percentageInput = row.querySelector('.percentage-input');
            const pointInput = row.querySelector('.point-input');
     const documentsInput = row.querySelector('.required-documents-input');

const rowData = {
           goal: goalSelect?.value || '',
                percentage: parseInt(percentageInput?.value || '0'),
                points: parseInt(pointInput?.value || '0'),
                documentNames: documentsInput?.value 
   ? documentsInput.value.split(',').map(d => d.trim()).filter(d => d)
           : []
            };

            // Include all rows (even empty ones for draft purposes)
   if (rowData.goal || rowData.percentage > 0 || rowData.points > 0) {
            rows.push(rowData);
         }
        });

const maxTotalPoints = parseInt(document.getElementById('max-total-points')?.textContent || '20');

      return {
            maxTotalPoints: maxTotalPoints,
    rows: rows
        };
    }

    // Save preferential goals to database
    async function savePreferentialGoals() {
      const model = serializePreferentialGoals();

        try {
       const response = await fetch(API.save, {
    method: 'POST',
         headers: {
          'Content-Type': 'application/json',
                },
        body: JSON.stringify(model)
 });

   const result = await response.json();
 
            if (result.success) {
     console.log('? Preferential goals saved successfully');
      return true;
    } else {
           console.error('? Save failed:', result.message);
           return false;
          }
        } catch (error) {
            console.error('? Save error:', error);
            return false;
     }
    }

    // Load preferential goals from database and populate the table
    async function loadPreferentialGoals() {
        try {
            const response = await fetch(API.load);
   const result = await response.json();

    if (result.success && result.data && result.data.rows && result.data.rows.length > 0) {
     console.log('? Loaded preferential goals:', result.data);
      await populateTable(result.data);
      return true;
   } else {
         console.log('?? No saved preferential goals found');
      return false;
    }
  } catch (error) {
            console.error('? Load error:', error);
  return false;
   }
 }

    // Populate the table with loaded data
    async function populateTable(data) {
        const tbody = document.getElementById('preferential-goals-tbody');
        const noGoalsRow = tbody.querySelector('.no-goals-row');
 
if (noGoalsRow) {
            noGoalsRow.style.display = 'none';
        }

 // Clear existing rows (except no-goals-row)
        tbody.querySelectorAll('.preferential-goal-row').forEach(row => row.remove());

        // Wait for available goals to be loaded
        if (window.availableGoals && window.availableGoals.length === 0) {
     await new Promise(resolve => setTimeout(resolve, 500));
        }

        // Add rows from loaded data
    for (let index = 0; index < data.rows.length; index++) {
            const rowData = data.rows[index];
          const template = document.getElementById('preferential-goal-row-template');
    const clone = document.importNode(template.content, true);

      // Update indices
     const inputs = clone.querySelectorAll('input, select');
        inputs.forEach(input => {
  if (input.name) {
        input.name = input.name.replace('{index}', index);
      }
   });

// Populate goal dropdown
        const goalDropdown = clone.querySelector('.goal-dropdown');
    if (goalDropdown && window.populateGoalDropdown) {
 window.populateGoalDropdown(goalDropdown, index);
            }

     // Set values immediately after cloning
    const percentageInput = clone.querySelector('.percentage-input');
          if (percentageInput) percentageInput.value = rowData.percentage || 0;

    const pointInput = clone.querySelector('.point-input');
    if (pointInput) pointInput.value = rowData.points || 0;

            const documentsInput = clone.querySelector('.required-documents-input');
    if (documentsInput && rowData.documentNames && rowData.documentNames.length > 0) {
     documentsInput.value = rowData.documentNames.join(',');
     
  // Update the count display
     const selectedCount = clone.querySelector('.selected-count');
   if (selectedCount) {
      selectedCount.textContent = rowData.documentNames.length;
  }
}

     // Setup required documents dropdown
  const requiredDocsContainer = clone.querySelector('.required-documents-container');
     if (requiredDocsContainer && window.setupRequiredDocumentsDropdown) {
  window.setupRequiredDocumentsDropdown(requiredDocsContainer, index);
    
      // Check the corresponding checkboxes after setup
   if (rowData.documentNames && rowData.documentNames.length > 0) {
          setTimeout(() => {
          const checkboxes = requiredDocsContainer.querySelectorAll('.dropdown-content input[type="checkbox"]');
            checkboxes.forEach(checkbox => {
         if (rowData.documentNames.includes(checkbox.value)) {
   checkbox.checked = true;
      }
            });
     // Update the display to show selected documents
            if (window.updateSelectedDocuments) {
   window.updateSelectedDocuments(requiredDocsContainer);
 }
          
  // Re-attach checkbox listeners after checking boxes to ensure "Other Relevant Certifications" handler works
     if (window.attachCheckboxListeners) {
       window.attachCheckboxListeners(requiredDocsContainer, index);
       }
     }, 100);
    } else {
          // Still need to attach listeners even if no documents are selected
      if (window.attachCheckboxListeners) {
              setTimeout(() => {
          window.attachCheckboxListeners(requiredDocsContainer, index);
       }, 100);
    }
    }
}

  // Add point input listener
 const newPointInput = clone.querySelector('.point-input');
    if (newPointInput && window.addPointInputListener) {
         const config = { maxTotalPoints: data.maxTotalPoints };
     window.addPointInputListener(newPointInput, config);
       }

       // Add event listeners for auto-save
   attachAutoSaveListeners(clone);

     // Append the row
            tbody.appendChild(clone);

   // Set goal dropdown value after appending (needs to be in DOM)
      setTimeout(() => {
        const addedDropdown = tbody.querySelector(`[name="PreferentialGoals[${index}].Goal"]`);
   if (addedDropdown && rowData.goal) {
    addedDropdown.value = rowData.goal;
           }
 }, 100);
      }

  // Update total points display
        if (window.updateTotalPointsDisplay) {
     const config = { maxTotalPoints: data.maxTotalPoints };
      setTimeout(() => window.updateTotalPointsDisplay(config), 200);
        }
    }

    // Attach auto-save listeners to form elements
    function attachAutoSaveListeners(element) {
   const inputs = element.querySelectorAll('input, select');
        
    inputs.forEach(input => {
            // Save on change
            input.addEventListener('change', debounce(async () => {
   await savePreferentialGoals();
       }, 500));

  // Save on blur for text inputs
          if (input.type === 'text' || input.type === 'number') {
         input.addEventListener('blur', debounce(async () => {
         await savePreferentialGoals();
        }, 300));
            }
        });
    }

    // Debounce helper
    function debounce(func, wait) {
   let timeout;
        return function executedFunction(...args) {
    const later = () => {
   clearTimeout(timeout);
     func(...args);
};
   clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }

    // Clear all preferential goals
    async function clearPreferentialGoals() {
     try {
 const response = await fetch(API.clear, {
          method: 'POST',
       headers: {
        'Content-Type': 'application/json',
   }
            });

            const result = await response.json();
            
if (result.success) {
       console.log('? Preferential goals cleared successfully');
    
       // Clear the table UI
        const tbody = document.getElementById('preferential-goals-tbody');
                tbody.querySelectorAll('.preferential-goal-row').forEach(row => row.remove());
          
              const noGoalsRow = tbody.querySelector('.no-goals-row');
          if (noGoalsRow) {
         noGoalsRow.style.display = '';
    }
        
         return true;
            } else {
           console.error('? Clear failed:', result.message);
         return false;
   }
     } catch (error) {
    console.error('? Clear error:', error);
    return false;
        }
    }

    // Expose functions globally
    window.PreferentialGoalsStorage = {
     save: savePreferentialGoals,
        load: loadPreferentialGoals,
        clear: clearPreferentialGoals,
        serialize: serializePreferentialGoals
    };

    // Auto-load on page load (with delay to ensure other scripts are loaded)
    document.addEventListener('DOMContentLoaded', async function() {
      // Wait for other initialization to complete
 setTimeout(async function() {
            console.log('?? Loading saved preferential goals from generic attribute...');
        const loaded = await loadPreferentialGoals();
      
 if (loaded) {
       // Disable the old draft system
             window.skipPreferentialGoalsDraftLoad = true;
   }
     }, 1000);
    });

// Hook into existing Clear Goals button
    setTimeout(function() {
        const clearButton = document.querySelector('.clean-preferential-goal-button');
        if (clearButton) {
   clearButton.addEventListener('click', async function() {
             await clearPreferentialGoals();
       });
     }
    }, 1000);

    // Auto-save before form submission
    const observeForm = setInterval(function() {
        const form = document.querySelector('#shopping-cart-form');
        if (form) {
   clearInterval(observeForm);
            
    form.addEventListener('submit', async function(e) {
   // Don't prevent default - let normal submit happen
      console.log('?? Auto-saving preferential goals before checkout...');
             await savePreferentialGoals();
 });
     }
    }, 500);

})();
