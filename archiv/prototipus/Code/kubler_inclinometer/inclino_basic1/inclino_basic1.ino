#include <ResponsiveAnalogRead.h>

const int pinX = A2;
const int pinY = A3;

ResponsiveAnalogRead analogX(pinX, true);
ResponsiveAnalogRead analogY(pinY, true);

void setup() {
  pinMode(pinX, INPUT);
  pinMode(pinY, INPUT);

  Serial.begin(9600);
}

void loop() {
  //int x = analogRead(pinX);
  //int y = analogRead(pinY);

  analogX.update();
  analogY.update();

  int x = analogX.getRawValue();
  int y = analogY.getRawValue();
  
  Serial.print(x);
  Serial.print(" ");
  Serial.println(y);

  delay(100);
}
