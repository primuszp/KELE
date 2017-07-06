const int enaPin = 6;
const int dirPin = 8;
const int pulPin = 5;

const int stepsPerRevolution = 20000;
const int x = 150;

void setup() {
  pinMode(enaPin, OUTPUT);
  pinMode(dirPin, OUTPUT);
  pinMode(pulPin, OUTPUT);

  digitalWrite(enaPin, LOW);
  delayMicroseconds (x);

  Serial.begin(9600);
}

void loop()
{

  //Irány
  digitalWrite(dirPin, HIGH);
  delayMicroseconds (x);

  for (int i = 0; i < stepsPerRevolution ; i++)
  {
    // Lépés
    digitalWrite(pulPin, HIGH);
    delayMicroseconds (x);
    digitalWrite(pulPin, LOW);
    delayMicroseconds (x);
  }

  //Irány
  digitalWrite(dirPin, LOW);
  delayMicroseconds (x);

  for (int i = 0; i < stepsPerRevolution ; i++)
  {
    // Lépés
    digitalWrite(pulPin, HIGH);
    delayMicroseconds (x);
    digitalWrite(pulPin, LOW);
    delayMicroseconds (x);
  }

  //Serial.println("Delay");
  delay(1000);
}
