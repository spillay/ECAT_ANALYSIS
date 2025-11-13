using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Office2010.Excel;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.Shared;
namespace Nop.Plugin.SITA.EvaluationPortal.Services
{

    /// <summary>
    /// Service to build SITA data table models for evaluation steps
    /// </summary>
    public interface ISitaTableBuilderService
    {
        /// <summary>
        /// Builds data table model for administrative evaluation step
        /// </summary>
        SitaDataTableModel BuildAdministrativeStepTable(List<BidEvaluationItemModel> bids, int rfqId);
        /// <summary>
        /// Builds data table model for technical evaluation step
        /// </summary>
        SitaDataTableModel BuildTechnicalStepTable(List<BidEvaluationItemModel> bids, int rfqId);
        /// <summary>
        /// Builds data table model for special conditions step
        /// </summary>
        SitaDataTableModel BuildSpecialConditionsStepTable(List<BidEvaluationItemModel> bids, int rfqId);
        /// <summary>
        /// Builds data table model for pricing calculation step
        /// </summary>
        SitaDataTableModel BuildPricingCalculationStepTable(List<BidEvaluationItemModel> bids, int rfqId);
    }
    /// <summary>
    /// Implementation of SITA table builder service
    /// </summary>
    public partial class SitaTableBuilderService : ISitaTableBuilderService
    {
        /// <summary>
        /// Builds data table model for administrative evaluation step
        /// </summary>
        public virtual SitaDataTableModel BuildAdministrativeStepTable(List<BidEvaluationItemModel> bids, int rfqId)
        {
            var model = new SitaDataTableModel
            {
                TableClass = "sita-data-table evaluation-bids-table",
                ShowHeader = true,
                IsSortable = false
            };
            // Define columns for administrative step
            model.Columns = new List<SitaTableColumn>
            {
                // These columns contain HTML snippets (strong/span/badge) so mark them as HTML
                new SitaTableColumn { Key = "BidReference", DisplayName = "Bid Reference", CssClass = "", Width = "15%", IsHtml = true },
new SitaTableColumn { Key = "Supplier", DisplayName = "Supplier", CssClass = "", Width = "20%" },
                new SitaTableColumn { Key = "SubmissionDate", DisplayName = "Submitted on", CssClass = "", Width = "14%" },
                new SitaTableColumn { Key = "CSDStatus", DisplayName = "CSD Status", CssClass = "", Width = "10%", IsHtml = true },
  new SitaTableColumn { Key = "Status", DisplayName = "Status", CssClass = "", Width = "11%", IsHtml = true },
   new SitaTableColumn { Key = "Actions", DisplayName = "Actions", CssClass = "", Width = "15%", IsHtml = true }
            };

            // Build rows from bid data
            foreach (var bid in bids)
            {
                var row = new SitaTableRow
                {
                    RowId = $"bid-row-{bid.BidId}",
                    CssClass = GetRowCssClass(bid)
                };
                row.Cells = new Dictionary<string, object>
                {
                    ["BidReference"] = $"<strong>{bid.BidReference}</strong>",
                    ["Supplier"] = bid.SupplierName,
                    ["SubmissionDate"] = bid.SubmissionDate.ToString("dd/MM/yyyy"),
                    ["CSDStatus"] = BuildCSDStatusBadge(bid),
                    ["Status"] = BuildStatusBadge(bid),
                    ["Actions"] = BuildAdministrativeActions(bid, rfqId)
                };
                // Set HTML flag for columns that contain HTML
                row.DataAttributes.Add("bid-id", bid.BidId.ToString());
                row.DataAttributes.Add("bid-reference", bid.BidReference);
                model.Rows.Add(row);
            }
            return model;
        }
        /// <summary>
        /// Builds data table model for technical evaluation step
        /// </summary>
        public virtual SitaDataTableModel BuildTechnicalStepTable(List<BidEvaluationItemModel> bids, int rfqId)
        {
            var model = new SitaDataTableModel
            {
                TableClass = "sita-data-table evaluation-bids-table",
                ShowHeader = true,
                IsSortable = false
            };
            // Define columns for technical step
            model.Columns = new List<SitaTableColumn>
            {
 new SitaTableColumn { Key = "BidReference", DisplayName = "Bid Reference", CssClass = "", Width = "15%", IsHtml = true },
                new SitaTableColumn { Key = "Supplier", DisplayName = "Supplier", CssClass = "", Width = "20%" },
   new SitaTableColumn { Key = "Submitted", DisplayName = "Submitted", CssClass = "", Width = "13%" },
                new SitaTableColumn { Key = "ClausesStatus", DisplayName = "Clauses Status", CssClass = "", Width = "15%", IsHtml = true },
                new SitaTableColumn { Key = "Status", DisplayName = "Status", CssClass = "", Width = "15%", IsHtml = true },
                new SitaTableColumn { Key = "Actions", DisplayName = "Actions", CssClass = "", Width = "30%", IsHtml = true }
            };

            // Build rows - implementation similar to administrative step
            // This would be implemented with technical-specific data
            foreach (var bid in bids)
            {
                var row = new SitaTableRow
                {
                    RowId = $"bid-row-{bid.BidId}",
                    CssClass = GetRowCssClass(bid)
                };
                row.Cells = new Dictionary<string, object>
                {
                    ["BidReference"] = $"<strong>{bid.BidReference}</strong>",
                    ["Supplier"] = bid.SupplierName,
                    ["Submitted"] = bid.SubmissionDate.ToString("dd/MM/yyyy"),
                    ["ClausesStatus"] = BuildClausesStatusBadge(bid),
                    ["Status"] = BuildStatusBadge(bid),
                    ["Actions"] = BuildTechnicalActions(bid, rfqId)
                };
                row.DataAttributes.Add("bid-id", bid.BidId.ToString());
                model.Rows.Add(row);
            }
            return model;
        }
        /// <summary>
        /// Builds data table model for special conditions step
        /// </summary>
        public virtual SitaDataTableModel BuildSpecialConditionsStepTable(List<BidEvaluationItemModel> bids, int rfqId)
        {
            var model = new SitaDataTableModel
            {
                TableClass = "sita-data-table evaluation-bids-table",
                ShowHeader = true,
                IsSortable = false
            };
            // Define columns for special conditions step
            model.Columns = new List<SitaTableColumn>
            {
                new SitaTableColumn { Key = "BidReference", DisplayName = "Bid Reference", CssClass = "", Width = "15%", IsHtml = true },
                new SitaTableColumn { Key = "Supplier", DisplayName = "Supplier", CssClass = "", Width = "20%" },
                new SitaTableColumn { Key = "BidAmount", DisplayName = "Bid Amount", CssClass = "", Width = "15%", TextAlign = "right", IsHtml = true },
                new SitaTableColumn { Key = "SpecialConditions", DisplayName = "Special Conditions", CssClass = "", Width = "20%", IsHtml = true },
                new SitaTableColumn { Key = "Status", DisplayName = "Status", CssClass = "", Width = "15%", IsHtml = true },
                new SitaTableColumn { Key = "Actions", DisplayName = "Actions", CssClass = "", Width = "15%", IsHtml = true }
            };
            // Build rows - implementation for special conditions specific data
            foreach (var bid in bids)
            {
                var row = new SitaTableRow
                {
                    RowId = bid.BidId.ToString(),
                    CssClass = GetRowCssClass(bid)
                };
                // Bid Reference with strong formatting
                row.Cells["BidReference"] = $"<strong>{bid.BidReference}</strong>";
                // Supplier name
                row.Cells["Supplier"] = bid.SupplierName;
                // Bid amount with currency formatting
                row.Cells["BidAmount"] = $"<span class=\"text-success font-weight-bold\">R {bid.BidAmount:N2}</span>";
                // Special conditions acceptance status
                var conditionsHtml = "";
                if (bid.AcceptAllSpecialConditions)
                {
                    conditionsHtml = "<span class=\"badge badge-success\"><i class=\"fas fa-check\"></i> All Accepted</span>";
                }
                else
                {
                    conditionsHtml = "<span class=\"badge badge-warning\"><i class=\"fas fa-exclamation-triangle\"></i> Partial Acceptance</span>";
                    if (!string.IsNullOrEmpty(bid.AlternativeSolution))
                    {
                        conditionsHtml += "<br><small class=\"text-muted\">Alternative proposed</small>";
                    }
                }
                row.Cells["SpecialConditions"] = conditionsHtml;
                // Evaluation status
                var statusHtml = "";
                if (bid.SpecialConditionsAccepted.HasValue)
                {
                    statusHtml = bid.SpecialConditionsAccepted.Value
                        ? "<span class=\"badge badge-success\"><i class=\"fas fa-check\"></i> Accepted</span>"
                        : "<span class=\"badge badge-danger\"><i class=\"fas fa-times\"></i> Rejected</span>";
                }
                else
                {
                    statusHtml = "<span class=\"badge badge-secondary\"><i class=\"fas fa-clock\"></i> Pending</span>";
                }
                row.Cells["Status"] = statusHtml;
                // Action buttons
                var actionsHtml = $@"
                    <div class=""btn-group"" role=""group"">
                        <button type=""button"" class=""sita-btn btn-sm btn-primary"" onclick=""viewSpecialConditions({bid.BidId})"">
                            <i class=""fas fa-eye""></i> Review
                        </button>
                    </div>";
                row.Cells["Actions"] = actionsHtml;
                model.Rows.Add(row);
            }
            return model;
        }
        /// <summary>
        /// Builds data table model for pricing calculation step
        /// </summary>
        public virtual SitaDataTableModel BuildPricingCalculationStepTable(List<BidEvaluationItemModel> bids, int rfqId)
        {
            var model = new SitaDataTableModel
            {
                TableClass = "sita-data-table evaluation-bids-table pricing-calculation-table",
                ShowHeader = true,
                IsSortable = true
            };
            // Define columns for pricing calculation step
            model.Columns = new List<SitaTableColumn>
            {
                new SitaTableColumn { Key = "BidReference", DisplayName = "Bid Reference", CssClass = "", Width = "15%", IsHtml = true },
                new SitaTableColumn { Key = "Supplier", DisplayName = "Supplier", CssClass = "", Width = "12%" },
                new SitaTableColumn { Key = "BidAmount", DisplayName = "Bid Amount", CssClass = "", Width = "12%", TextAlign = "right", IsHtml = true },
                // new SitaTableColumn { Key = "AdjustmentFactors", DisplayName = "Adjustment Factors", CssClass = "", Width = "15%", IsHtml = true },
                // new SitaTableColumn { Key = "AdjustedAmount", DisplayName = "Adjusted Amount", CssClass = "", Width = "12%", TextAlign = "right", IsHtml = true },
                new SitaTableColumn { Key = "Ranking", DisplayName = "Ranking", CssClass = "", Width = "6%", TextAlign = "center", IsHtml = true },
                new SitaTableColumn { Key = "Status", DisplayName = "Status", CssClass = "", Width = "25%", IsHtml = true },
                new SitaTableColumn { Key = "Actions", DisplayName = "Actions", CssClass = "", Width = "15%", IsHtml = true }
            };
            // Sort bids by adjusted amount for ranking (lowest first)
            var sortedBids = bids.OrderBy(b => b.BidAmount).ToList();
            // Build rows from bid data
            for (int i = 0; i < sortedBids.Count; i++)
            {
                var bid = sortedBids[i];
                var row = new SitaTableRow
                {
                    RowId = $"bid-row-{bid.BidId}",
                    CssClass = GetRowCssClass(bid)
                };
                row.Cells = new Dictionary<string, object>
                {
                    ["BidReference"] = $"<strong>{bid.BidReference}</strong>",
                    ["Supplier"] = bid.SupplierName,
                    ["BidAmount"] = $"<span class=\"currency\">R {bid.BidAmount:N2}</span>",
                    // ["AdjustmentFactors"] = BuildAdjustmentFactorsHtml(bid),
                    // ["AdjustedAmount"] = BuildAdjustedAmountHtml(bid),
                    ["Ranking"] = BuildRankingBadge(i + 1),
                    ["Status"] = BuildStatusBadge(bid),
                    ["Actions"] = BuildPricingCalculationActions(bid, rfqId)
                };
                row.DataAttributes.Add("bid-id", bid.BidId.ToString());
                row.DataAttributes.Add("bid-reference", bid.BidReference);
                row.DataAttributes.Add("ranking", (i + 1).ToString());
                model.Rows.Add(row);
            }
            return model;
        }
        #region Utility Methods
        /// <summary>
        /// Gets CSS class for table row based on bid status
        /// </summary>
        protected virtual string GetRowCssClass(BidEvaluationItemModel bid)
        {
            if (bid.IsQualified)
                return "sita-row-success";
            if (!string.IsNullOrEmpty(bid.EvaluationStatus) && bid.EvaluationStatus.Contains("Disqualified"))
                return "sita-row-danger";
            return "";
        }
        /// <summary>
        /// Builds CSD status badge HTML
        /// </summary>
        protected virtual string BuildCSDStatusBadge(BidEvaluationItemModel bid)
        {
            if (bid.CSDPassed)
            {
                return @"<span class=""sita-status sita-status-success"">
                            <i class=""fas fa-check""></i> Verified
                        </span>";
            }
            return @"<span class=""sita-status sita-status-warning"">
                        <i class=""fas fa-clock""></i> Pending
                    </span>";
        }
        /// <summary>
        /// Builds tax compliance badge HTML
        /// </summary>
        protected virtual string BuildTaxComplianceBadge(BidEvaluationItemModel bid)
        {
            if (bid.ClausesPassed)
            {
                return @"<span class=""sita-status sita-status-success"">
                            <i class=""fas fa-check""></i> Compliant
                        </span>";
            }
            return @"<span class=""sita-status sita-status-warning"">
                        <i class=""fas fa-clock""></i> Pending
                    </span>";
        }
        protected virtual string BuildClausesStatusBadge(BidEvaluationItemModel bid)
        {
            if (bid.ClausesPassed)
            {
                return @"<span class=""sita-status sita-status-success"">
                            <i class=""fas fa-check""></i> Compliant
                        </span>";
            }
            return @"<span class=""sita-status sita-status-warning"">
                        <i class=""fas fa-clock""></i> Not-Compliant
                    </span>";
        }
        /// <summary>
        /// Builds status badge HTML with enhanced formatting
        /// </summary>
        protected virtual string BuildStatusBadge(BidEvaluationItemModel bid)
        {
            if (bid.IsQualified)
            {
                var statusText = bid.EvaluationStatus?.StartsWith("Qualified") == true ? bid.EvaluationStatus : "Qualified";
                return $@"<span class=""sita-status sita-status-success"" title=""{bid.EvaluationStatus}"">
                            <i class=""fas fa-check""></i> {statusText}
                        </span>";
            }
            
            if (!string.IsNullOrEmpty(bid.EvaluationStatus) && bid.EvaluationStatus.Contains("Disqualified"))
            {
                var displayText = bid.EvaluationStatus.Length > 50
                    ? bid.EvaluationStatus.Substring(0, 47) + "..."
                    : bid.EvaluationStatus;
                return $@"<span class=""sita-status sita-status-danger"" title=""{bid.EvaluationStatus}"">
                            <i class=""fas fa-times""></i> {displayText}
                        </span>";
            }
            
            // Pending status
            var pendingTitle = string.IsNullOrEmpty(bid.EvaluationStatus) ? "Evaluation pending" : bid.EvaluationStatus;
            var pendingText = "Pending";
            if (!string.IsNullOrEmpty(bid.EvaluationStatus) && bid.EvaluationStatus.Length > 30)
            {
                pendingText = bid.EvaluationStatus.Substring(0, 27) + "...";
            }
            else if (!string.IsNullOrEmpty(bid.EvaluationStatus))
            {
                pendingText = bid.EvaluationStatus;
            }
            
            return $@"<span class=""sita-status sita-status-warning"" title=""{pendingTitle}"">
                        <i class=""fas fa-clock""></i> {pendingText}
                    </span>";
        }
        /// <summary>
        /// Builds technical score badge HTML
        /// </summary>
        protected virtual string BuildTechnicalScoreBadge(BidEvaluationItemModel bid)
        {
            if (bid.TechnicalScore > 0)
            {
                var scoreClass = bid.TechnicalScore >= 70 ? "sita-status-success" : "sita-status-danger";
                var passFailText = bid.TechnicalScore >= 70 ? "Pass" : "Fail";
                return $@"<div class=""sita-score-container"">
                            <span class=""sita-status {scoreClass}"">{bid.TechnicalScore:F1}%</span>
                            <small class=""sita-status-text"">{passFailText}</small>
                        </div>";
            }
            return @"<span class=""sita-status sita-status-secondary"">
                        <i class=""fas fa-clock""></i> Pending
                    </span>";
        }

        protected virtual string BuildAdministrativeActions(BidEvaluationItemModel bid, int rfqId)
        {
            var action = $@"
<select id='actionDropdown_{bid.BidId}' 
        onchange='handleBidAction(this.value, {bid.BidId}, {rfqId})'
        class='sita-select'
        style='background-color: var(--sita-primary); color: white; 
               padding: 4px 10px; font-size: 13px; 
               border: none; border-radius: 4px; cursor: pointer; 
               height: auto; line-height: 1.3; min-width: 160px;'>
    <option value='' disabled selected>Select Document...</option>
    <option value='csd' title='View CSD evaluation details'>CSD Results</option>
    <option value='sbd' title='View SBD documents'>SBD Documents</option>";

            // Show Qualify / Disqualify if pending
            if (!bid.IsQualified && string.IsNullOrEmpty(bid.EvaluationStatus))
            {
                action += @"
    <option value='qualify'>Qualify</option>
    <option value='disqualify'>Disqualify</option>";
            }

            // Show View Reasons if applicable
            if (bid.ShowViewReasons)
            {
                action += @"
    <option value='viewReasons'>View Reasons</option>";
            }

            action += "</select>";

            // JS handler for dropdown actions
            action += $@"
<script>
function handleBidAction(action, bidId, rfqId) {{
    switch(action) {{
        case 'csd':
            showEvaluationDetails(bidId);
            break;
        case 'sbd':
            if (typeof viewSBDDocuments === 'function') {{
                viewSBDDocuments(bidId);
            }}
            break;
        case 'qualify':
            if (typeof evaluateBid === 'function') evaluateBid(bidId, true, 'Administrative evaluation passed');
            break;
        case 'disqualify':
            if (typeof showDisqualificationModal === 'function') showDisqualificationModal(bidId, '');
            break;
        case 'viewReasons':
            if (typeof viewEvaluationReasons === 'function') viewEvaluationReasons(bidId);
            break;
    }}
    // Reset dropdown to default after action
    document.getElementById('actionDropdown_' + bidId).selectedIndex = 0;
}}
</script>";

            return action;
        }




        /// <summary>
        /// Builds action buttons HTML for administrative step
        /// </summary>
        protected virtual string BuildAdministrativeActions2(BidEvaluationItemModel bid, int rfqId)
        {
            var actions = "<div class=\"btn-group\" role=\"group\">";
            // CSD Results button - always show to allow viewing evaluation details
            actions += $@"
                <button type=""button"" 
                        class=""sita-btn sita-btn-primary btn-view-details""
                        data-bid-id=""{bid.BidId}""
                        title=""View CSD evaluation details"">
                    <i class=""fas fa-eye""></i> CSD Results
                </button>";
            // SBD Documents button - for reviewing submitted documents
            actions += $@"
  <button type=""button"" class=""sita-btn btn-sm btn-primary"" 
                        onclick=""viewSBDDocuments({bid.BidId})"">
                    <i class=""fas fa-file-alt""></i> SBD Documents
                </button>";

           

            if (!bid.IsQualified && string.IsNullOrEmpty(bid.EvaluationStatus))
            {
                actions += $@"
                    <button type=""button"" class=""sita-btn btn-sm btn-success"" 
                            onclick=""evaluateBid({bid.BidId}, true, 'Administrative evaluation passed')"">
                        <i class=""fas fa-check""></i> Qualify
                    </button>
                    <button type=""button"" class=""sita-btn btn-sm btn-danger"" 
                            onclick=""showDisqualificationModal({bid.BidId}, '{bid.BidReference}')"">
                        <i class=""fas fa-times""></i> Disqualify
                    </button>";
            }
            if (bid.ShowViewReasons)
            {
                actions += $@"
                    <button type=""button"" class=""sita-btn btn-sm btn-info"" 
                            onclick=""viewEvaluationReasons({bid.BidId})"">
                        <i class=""fas fa-eye""></i> View Reasons
                    </button>";
            }
            actions += "</div>";
            return actions;
        }
        /// <summary>
        /// Builds action buttons HTML for technical step
        /// </summary>
        protected virtual string BuildTechnicalActions(BidEvaluationItemModel bid, int rfqId)
        {
            var actions = "<div class=\"btn-group\" role=\"group\">";
           
            // RFQ Clauses button - always show to allow reviewing clauses
            actions += $@"
                 <button type=""button"" 
                         class=""sita-btn btn-sm btn-primary""
                         onclick=""viewRFQClauses({bid.BidId}, {rfqId})""
                         data-bid-id=""{bid.BidId}""
                         data-rfq-id=""{rfqId}""
                         title=""Review RFQ clauses compliance"">
                     <i class=""fas fa-list-ul""></i> RFQ Clauses
                 </button>";

            // Technical Details button - show technical submission details
            actions += $@"
                <button type=""button"" class=""sita-btn btn-sm btn-info"" 
                        onclick=""viewTechnicalDetails({bid.BidId}, {rfqId})"">
                    <i class=""fas fa-file-alt""></i> Details
                </button>";

            // Add evaluate actions if not already evaluated
            if (!bid.IsQualified && string.IsNullOrEmpty(bid.EvaluationStatus))
            {
                actions += $@"
                    <button type=""button"" class=""sita-btn btn-sm btn-success"" 
                            onclick=""evaluateTechnicalBid({bid.BidId}, true, 'Technical evaluation passed')"">
                        <i class=""fas fa-check""></i> Mark Compliant
                    </button>
                    <button type=""button"" class=""sita-btn btn-sm btn-danger"" 
                            onclick=""evaluateTechnicalBid({bid.BidId}, false, '')"">
                        <i class=""fas fa-times""></i> Mark Non-Compliant
                    </button>";
            }

            // Add view reasons button if applicable
            if (bid.ShowViewReasons)
            {
                actions += $@"
                    <button type=""button"" class=""sita-btn btn-sm btn-warning"" 
                            onclick=""viewEvaluationReasons({bid.BidId})"">
                        <i class=""fas fa-eye""></i> View Reasons
                    </button>";
            }

            actions += "</div>";
            return actions;
        }
        /// <summary>
        /// Builds adjustment factors HTML for pricing calculation
        /// </summary>
        protected virtual string BuildAdjustmentFactorsHtml(BidEvaluationItemModel bid)
        {
            var factorsHtml = "<div class=\"adjustment-factors\">";
            // Check if there are any adjustments
            // if (bid.LocalContentPercentage > 0 || bid.BBBEEContribution > 0 || bid.HasPreferencePoints)
            // {
            //     factorsHtml += "<ul class=\"list-unstyled mb-0\">";
            //     if (bid.LocalContentPercentage > 0)
            //     {
            //         factorsHtml += $"<li><small><i class=\"fas fa-flag text-success\"></i> Local Content: {bid.LocalContentPercentage}%</small></li>";
            //     }
            //     if (bid.BBBEEContribution > 0)
            //     {
            //         factorsHtml += $"<li><small><i class=\"fas fa-star text-warning\"></i> B-BBEE: {bid.BBBEEContribution}%</small></li>";
            //     }
            //     if (bid.HasPreferencePoints)
            //     {
            //         factorsHtml += $"<li><small><i class=\"fas fa-plus text-info\"></i> Preference Points Applied</small></li>";
            //     }
            //     factorsHtml += "</ul>";
            // }
            // else
            // {
            //     factorsHtml += "<span class=\"text-muted\"><small>No adjustments</small></span>";
            // }
            // factorsHtml += "</div>";
            return factorsHtml;
        }
        /// <summary>
        /// Builds adjusted amount HTML for pricing calculation
        /// </summary>
        protected virtual string BuildAdjustedAmountHtml(BidEvaluationItemModel bid)
        {
            // var adjustedAmount = bid.AdjustedBidAmount ?? bid.BidAmount;
            // var hasAdjustment = bid.AdjustedBidAmount.HasValue && bid.AdjustedBidAmount != bid.BidAmount;
            // if (hasAdjustment)
            // {
            //     var difference = bid.BidAmount - adjustedAmount;
            //     var isReduction = difference > 0;
            //     var differenceClass = isReduction ? "text-success" : "text-danger";
            //     var icon = isReduction ? "fas fa-arrow-down" : "fas fa-arrow-up";
            //     return $@"<div class=""adjusted-amount"">
            //                 <span class=""currency font-weight-bold"">R {adjustedAmount:N2}</span>
            //                 <br>
            //                 <small class=""{differenceClass}"">
            //                     <i class=""{icon}""></i> R {Math.abs(difference):N2}
            //                 </small>
            //               </div>";
            // }
            // return $"<span class=\"currency\">R {adjustedAmount:N2}</span>";
            return "";
        }
        /// <summary>
        /// Builds ranking badge HTML
        /// </summary>
        protected virtual string BuildRankingBadge(int ranking)
        {
            var badgeClass = ranking switch
            {
                1 => "badge-success",
                2 => "badge-warning",
                3 => "badge-info",
                _ => "badge-secondary"
            };
            var icon = ranking switch
            {
                1 => "fas fa-trophy",
                2 => "fas fa-medal",
                3 => "fas fa-award",
                _ => "fas fa-hashtag"
            };
            return $"<span class=\"badge {badgeClass}\"><i class=\"{icon}\"></i> {ranking}</span>";
        }
        /// <summary>
        /// Builds action buttons HTML for pricing calculation step
        /// </summary>
        protected virtual string BuildPricingCalculationActions(BidEvaluationItemModel bid, int rfqId)
        {
            var actions = @"
        <div style='display: flex; align-items: center; gap: 10px;'>
            <button type='button'
                    class='sita-btn btn btn-primary btn-md'
                    onclick='viewPricingCalculation(" + bid.BidId + @")'
                    title='View detailed pricing calculation'>
                <i class='fas fa-calculator me-1'></i> Details
            </button>

            <button type='button'
                    class='sita-btn btn btn-secondary btn-md'
                    onclick='evaluateGoals(" + bid.BidId + @")'
                    title='Adjust pricing factors'>
                <i class='fas fa-clipboard-list me-1'></i> Evaluate Goals
            </button>
        </div>";

            return actions;
        }



        #endregion
    }

}
