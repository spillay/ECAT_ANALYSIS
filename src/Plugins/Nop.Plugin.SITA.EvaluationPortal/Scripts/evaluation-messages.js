/* Evaluation Messages JavaScript */
var EvaluationMessages = {
  init: function () {
    this.bindEvents();
    this.autoScrollToBottom();
    this.markUnreadAsRead();
    this.setupCharacterCounter();
    this.setupFormValidation();
  },

  bindEvents: function () {
    // New message button
    $(document).on("click", "#newMessageBtn", function () {
      EvaluationMessages.showComposeModal();
    });

    // Reply button
    $(document).on("click", ".reply-btn", function () {
      var messageId = $(this).data("message-id");
      var subject = $(this).data("subject");
      EvaluationMessages.showReplyModal(messageId, subject);
    });

    // Message form submission
    $(document).on("submit", "#messageForm", function (e) {
      e.preventDefault();
      EvaluationMessages.sendMessage();
    });

    // Mark as read when clicking on unread messages
    $(document).on("click", ".message-item.unread", function () {
      var messageId = $(this).data("message-id");
      if (messageId) {
        EvaluationMessages.markAsRead(messageId);
      }
    });

    // Close modal event
    $("#messageComposeModal").on("hidden.bs.modal", function () {
      EvaluationMessages.resetMessageForm();
    });

    // Message type change
    $(document).on("change", "#messageType", function () {
      EvaluationMessages.updateMessageTypeHelp($(this).val());
    });

    // Urgent checkbox change
    $(document).on("change", "#isUrgent", function () {
      if ($(this).is(":checked")) {
        $("#responseDeadlineGroup").show();
      } else {
        $("#responseDeadlineGroup").hide();
        $("#responseDeadline").val("");
      }
    });
  },

  autoScrollToBottom: function () {
    var messageList = document.getElementById("messageList");
    if (messageList) {
      setTimeout(function () {
        messageList.scrollTop = messageList.scrollHeight;
      }, 100);
    }
  },

  markUnreadAsRead: function () {
    $(".message-item.unread").each(function () {
      var messageId = $(this).data("message-id");
      if (messageId) {
        // Only mark as read if this message is TO the current user
        var currentUserId = $("#currentUserId").val();
        var toUserId = $(this).find(".message-meta").data("to-user-id");

        if (currentUserId && toUserId && currentUserId == toUserId) {
          EvaluationMessages.markAsRead(messageId);
        }
      }
    });
  },

  setupCharacterCounter: function () {
    $(document).on("input", "#messageBody", function () {
      var count = $(this).val().length;
      var maxLength = 4000;

      $("#charCount").text(count);

      if (count > maxLength * 0.9) {
        $("#charCount").addClass("text-warning");
      } else {
        $("#charCount").removeClass("text-warning");
      }

      if (count >= maxLength) {
        $("#charCount").addClass("text-danger").removeClass("text-warning");
      } else {
        $("#charCount").removeClass("text-danger");
      }
    });

    $(document).on("input", "#subject", function () {
      var count = $(this).val().length;
      var maxLength = 200;

      if (count >= maxLength * 0.9) {
        $(this).addClass("border-warning");
      } else {
        $(this).removeClass("border-warning");
      }

      if (count >= maxLength) {
        $(this).addClass("border-danger").removeClass("border-warning");
      } else {
        $(this).removeClass("border-danger");
      }
    });
  },

  setupFormValidation: function () {
    // Real-time validation
    $(document).on("blur", "#subject", function () {
      EvaluationMessages.validateField($(this), "Subject is required");
    });

    $(document).on("blur", "#messageBody", function () {
      EvaluationMessages.validateField($(this), "Message body is required");
    });

    $(document).on("change", "#messageType", function () {
      EvaluationMessages.validateField($(this), "Please select a message type");
    });
  },

  validateField: function ($field, errorMessage) {
    var value = $field.val().trim();
    var $feedback = $field.next(".invalid-feedback");

    if (!value) {
      $field.addClass("is-invalid").removeClass("is-valid");
      if ($feedback.length === 0) {
        $field.after(
          '<div class="invalid-feedback">' + errorMessage + "</div>"
        );
      } else {
        $feedback.text(errorMessage);
      }
      return false;
    } else {
      $field.addClass("is-valid").removeClass("is-invalid");
      $feedback.remove();
      return true;
    }
  },

  showComposeModal: function () {
    this.resetMessageForm();
    $("#modalTitle").text("Send New Message");
    $("#messageComposeModal").modal("show");

    // Focus on message type
    setTimeout(function () {
      $("#messageType").focus();
    }, 500);
  },

  showReplyModal: function (messageId, subject) {
    this.resetMessageForm();
    $("#modalTitle").text("Reply to Message");
    $("#parentMessageId").val(messageId);

    // Set subject for reply
    var replySubject = subject;
    if (!replySubject.startsWith("Re: ")) {
      replySubject = "Re: " + replySubject;
    }
    $("#subject").val(replySubject);

    $("#messageComposeModal").modal("show");

    // Focus on message body for replies
    setTimeout(function () {
      $("#messageBody").focus();
    }, 500);
  },

  resetMessageForm: function () {
    $("#messageForm")[0].reset();
    $("#parentMessageId").val("");
    $("#charCount").text("0").removeClass("text-warning text-danger");
    $(".form-control").removeClass(
      "is-valid is-invalid border-warning border-danger"
    );
    $(".invalid-feedback").remove();
    $("#responseDeadlineGroup").hide();
    this.updateMessageTypeHelp("");
  },

  updateMessageTypeHelp: function (messageType) {
    var helpText = "";

    switch (messageType) {
      case "Clarification":
        helpText =
          "Request clarification on bid requirements or specifications.";
        break;
      case "TechnicalQuery":
        helpText = "Ask questions about technical aspects of the proposal.";
        break;
      case "ComplianceQuery":
        helpText = "Inquire about compliance requirements or documentation.";
        break;
      case "DocumentClarification":
        helpText = "Request clarification about submitted documents.";
        break;
      case "PricingClarification":
        helpText = "Ask questions about pricing details or breakdown.";
        break;
      case "GeneralInquiry":
        helpText = "General questions about the bid submission.";
        break;
      case "AdminNotice":
        helpText = "Administrative notices or procedural information.";
        break;
    }

    var $helpElement = $("#messageTypeHelp");
    if (helpText) {
      if ($helpElement.length === 0) {
        $("#messageType").after(
          '<small id="messageTypeHelp" class="form-text text-muted"></small>'
        );
        $helpElement = $("#messageTypeHelp");
      }
      $helpElement.text(helpText).fadeIn();
    } else {
      $helpElement.fadeOut();
    }
  },

  sendMessage: function () {
    var $form = $("#messageForm");

    // Validate form
    var isValid = true;
    isValid &= this.validateField($("#subject"), "Subject is required");
    isValid &= this.validateField(
      $("#messageBody"),
      "Message body is required"
    );
    isValid &= this.validateField(
      $("#messageType"),
      "Please select a message type"
    );

    if (!isValid) {
      this.showNotification("Please correct the errors below", "error");
      return;
    }

    var formData = {
      BidSubmissionId: $("#bidSubmissionId").val(),
      ParentMessageId: $("#parentMessageId").val() || null,
      Subject: $("#subject").val(),
      MessageBody: $("#messageBody").val(),
      MessageType: $("#messageType").val(),
      IsUrgent: $("#isUrgent").is(":checked"),
      ResponseDeadline: $("#responseDeadline").val() || null,
      ToCustomerId: $("#toCustomerId").val(), // This needs to be set properly
    };

    var $submitBtn = $("#sendMessageBtn");
    var originalText = $submitBtn.html();

    $submitBtn
      .prop("disabled", true)
      .html('<i class="fas fa-spinner fa-spin"></i> Sending...');

    $.ajax({
      url: $form.data("send-url") || "/EvaluationMessage/SendMessage",
      type: "POST",
      data: formData,
      success: function (response) {
        if (response.success) {
          $("#messageComposeModal").modal("hide");
          EvaluationMessages.showNotification(
            "Message sent successfully",
            "success"
          );

          // Reload the page to show new message
          setTimeout(function () {
            window.location.reload();
          }, 1000);
        } else {
          EvaluationMessages.showNotification(
            response.message || "Failed to send message",
            "error"
          );
        }
      },
      error: function (xhr, status, error) {
        var errorMessage = "An error occurred while sending the message";

        if (xhr.responseJSON && xhr.responseJSON.message) {
          errorMessage = xhr.responseJSON.message;
        } else if (xhr.status === 401) {
          errorMessage = "You are not authorized to perform this action";
        } else if (xhr.status === 403) {
          errorMessage = "Access denied";
        }

        EvaluationMessages.showNotification(errorMessage, "error");
      },
      complete: function () {
        $submitBtn.prop("disabled", false).html(originalText);
      },
    });
  },

  markAsRead: function (messageId) {
    $.ajax({
      url: "/EvaluationMessage/MarkAsRead",
      type: "POST",
      data: { messageId: messageId },
      success: function (response) {
        if (response.success) {
          var $messageItem = $(
            '.message-item[data-message-id="' + messageId + '"]'
          );
          $messageItem.removeClass("unread");
          $messageItem.find(".unread-indicator").fadeOut();

          // Update unread count
          EvaluationMessages.updateUnreadCount();
        }
      },
      error: function () {
        // Silently fail for mark as read
        console.warn("Failed to mark message as read:", messageId);
      },
    });
  },

  updateUnreadCount: function () {
    $.ajax({
      url: "/EvaluationMessage/GetUnreadCount",
      type: "GET",
      success: function (response) {
        var count = response.count || 0;
        var $badge = $(".unread-count");

        if (count > 0) {
          $badge.text(count).show();
        } else {
          $badge.hide();
        }

        // Update page unread count
        var $pageUnread = $(".message-stats .unread-count");
        if (count > 0) {
          $pageUnread.text(count + " unread").show();
        } else {
          $pageUnread.hide();
        }
      },
    });
  },

  showNotification: function (message, type) {
    // Remove existing notifications
    $(".alert.evaluation-notification").remove();

    var alertClass = type === "success" ? "alert-success" : "alert-danger";
    var iconClass =
      type === "success"
        ? "fas fa-check-circle"
        : "fas fa-exclamation-triangle";

    var notification = $(
      '<div class="alert ' +
        alertClass +
        ' alert-dismissible fade show evaluation-notification" role="alert">' +
        '<i class="' +
        iconClass +
        '"></i> ' +
        message +
        '<button type="button" class="close" data-dismiss="alert" aria-label="Close">' +
        '<span aria-hidden="true">&times;</span>' +
        "</button>" +
        "</div>"
    );

    // Insert at top of page body
    $(".page-body").prepend(notification);

    // Auto-hide after 5 seconds
    setTimeout(function () {
      notification.fadeOut(function () {
        $(this).remove();
      });
    }, 5000);

    // Scroll to top to show notification
    $("html, body").animate({ scrollTop: 0 }, 300);
  },

  refreshMessages: function (bidSubmissionId) {
    if (!bidSubmissionId) return;

    $.ajax({
      url: "/EvaluationMessage/GetMessages",
      type: "GET",
      data: { bidSubmissionId: bidSubmissionId },
      success: function (response) {
        if (response.success) {
          // Refresh the message list
          // This would require rebuilding the message list HTML
          // For simplicity, we'll just reload the page
          window.location.reload();
        }
      },
      error: function () {
        console.warn("Failed to refresh messages");
      },
    });
  },

  // Utility function to format dates
  formatDate: function (dateString) {
    var date = new Date(dateString);
    var now = new Date();
    var diffMs = now - date;
    var diffMins = Math.floor(diffMs / 60000);
    var diffHours = Math.floor(diffMins / 60);
    var diffDays = Math.floor(diffHours / 24);

    if (diffMins < 1) {
      return "Just now";
    } else if (diffMins < 60) {
      return diffMins + " minutes ago";
    } else if (diffHours < 24) {
      return diffHours + " hours ago";
    } else if (diffDays === 1) {
      return "Yesterday";
    } else if (diffDays < 7) {
      return diffDays + " days ago";
    } else {
      return date.toLocaleDateString();
    }
  },
};

// Initialize when document is ready
$(document).ready(function () {
  if ($(".evaluation-messages").length > 0) {
    EvaluationMessages.init();
  }
});
