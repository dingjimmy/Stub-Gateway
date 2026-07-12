Feature: Distribute the service as a container image

  Rule: Service runs as a container image

    Example: Container image can be started successfully
      Given a container image for the stub gateway is available
      When the operator runs the image
      Then the container should start without errors

    Example: Container is live after startup
      Given a container running the stub gateway is started
      When the operator inspects the container health state
      Then the container is reported as live
