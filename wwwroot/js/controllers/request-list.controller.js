'use strict';

angular.module('requestApp')
  .controller('RequestListCtrl', ['$scope', '$location', 'AuthService', 'RequestService', function($scope, $location, AuthService, RequestService) {
    if (!AuthService.isAuthenticated()) {
      $location.path('/login');
      return;
    }

    $scope.user = AuthService.getUser();
    $scope.requests = [];

    $scope.load = function() {
      RequestService.list().then(function(response) {
        $scope.requests = response.data;
      });
    };

    $scope.canCreate = $scope.user.role === 'ASSY_G3';

    $scope.canApprove = function(request) {
      if ($scope.user.role === 'ASSY_G4' && request.currentStep === 'G4_ASSY') {
        return true;
      }
      if ($scope.user.role === 'MFE_G5' && request.currentStep === 'G5_MFE') {
        return true;
      }
      if ($scope.user.role === 'MFE_PIC' && request.currentStep === 'PIC_MFE') {
        return true;
      }
      return false;
    };

    $scope.create = function() {
      $location.path('/requests/new');
    };

    $scope.view = function(id) {
      $location.path('/requests/' + id);
    };

    $scope.load();
  }]);
