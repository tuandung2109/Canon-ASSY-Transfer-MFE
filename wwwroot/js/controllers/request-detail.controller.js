'use strict';

angular.module('requestApp')
  .controller('RequestDetailCtrl', ['$scope', '$routeParams', '$location', 'AuthService', 'RequestService', function($scope, $routeParams, $location, AuthService, RequestService) {
    if (!AuthService.isAuthenticated()) {
      $location.path('/login');
      return;
    }

    $scope.user = AuthService.getUser();
    $scope.request = null;
    $scope.history = [];
    $scope.actionData = { comment: '' };
    $scope.error = '';

    function load() {
      RequestService.get($routeParams.id)
        .then(function(response) {
          $scope.request = response.data.request;
          $scope.history = response.data.history;
        })
        .catch(function() {
          $scope.error = 'Không tìm thấy yêu cầu';
        });
    }

    $scope.canApprove = function() {
      if (!$scope.request) {
        return false;
      }
      if ($scope.request.status === 'APPROVED' || $scope.request.status === 'REJECTED') {
        return false;
      }
      if ($scope.user.role === 'ASSY_G4' && $scope.request.currentStep === 'G4_ASSY') {
        return true;
      }
      if ($scope.user.role === 'MFE_G5' && $scope.request.currentStep === 'G5_MFE') {
        return true;
      }
      if ($scope.user.role === 'MFE_PIC' && $scope.request.currentStep === 'PIC_MFE') {
        return true;
      }
      return false;
    };

    $scope.submitAction = function(action) {
      RequestService.approve($scope.request.id, action, $scope.actionData.comment)
        .then(function() {
          $scope.error = '';
          $scope.actionData.comment = '';
          load();
        })
        .catch(function() {
          $scope.error = 'Xử lý thất bại';
        });
    };

    load();
  }]);
