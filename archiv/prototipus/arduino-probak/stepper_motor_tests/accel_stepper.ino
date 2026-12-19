#include <AccelStepper.h>

//https://www.emanueletessore.com/arduino-stepper-motor-puldir-driver-dm542a/

const int enaPin = 6;
const int dirPin = 8;
const int pulPin = 5;
const int btnPin = 2;

int pos = 3600;

AccelStepper stepper(AccelStepper::DRIVER, pulPin, dirPin, 0xFF, 0xFF, false);

void setup() {
  pinMode(btnPin, INPUT);
  digitalWrite(btnPin, LOW);
  
  stepper.setEnablePin(enaPin);
  stepper.setMaxSpeed(3000);
  stepper.setAcceleration(1000);
  stepper.enableOutputs();
}

void loop() {
  if (digitalRead(btnPin) == HIGH)
  {
    if (stepper.distanceToGo() == 0)
    {
      delay(500);
      pos = -pos;
      stepper.moveTo(pos);
    }
    stepper.run();
  }

  //  for (int i = 0; i < 10; i++) {
  //    stepper.runToNewPosition(3000);
  //    stepper.runToNewPosition(0);
  //  }
  //  delay(100);
}
