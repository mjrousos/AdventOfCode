#[derive(Debug)]
pub enum Operation {
    Insert(i32),
    Multiply(i32),
    Divide(i32),
    Replace { target: i32, value: i32 },
    Octal,
    Back,
}

impl Operation {
    pub fn apply(&self, input: i32) -> i32 {
        match self {
            Operation::Insert(value) => (input * 10) + value,
            Operation::Multiply(value) => input * value,
            Operation::Divide(value) => input / value,
            Operation::Replace { target, value } => input
                .to_string()
                .replace(&target.to_string(), &value.to_string())
                .parse()
                .expect("Failed to parse replaced value"),
            Operation::Octal => format!("{input:o}")
                .parse()
                .expect("Failed to parse octal value"),
            Operation::Back => input / 10,
        }
    }

    pub fn parse(input: &str) -> Option<Operation> {
        let input = input.trim().trim_matches('[').trim_matches(']');

        if let Some(value) = input.strip_prefix("*") {
            return value.parse().ok().map(Self::Multiply);
        }

        if let Some(value) = input.strip_prefix("/")
            && let Ok(value) = value.parse()
            && value != 0
        {
            return Some(Operation::Divide(value));
        }

        if let Some(value) = input.strip_prefix("+")
            && let Ok(value) = value.parse()
        {
            return Some(Operation::Insert(value));
        }

        if input.contains("->") {
            let parts: Vec<&str> = input.split("->").collect();
            if parts.len() == 2
                && let (Ok(target), Ok(value)) = (parts[0].trim().parse(), parts[1].trim().parse())
            {
                return Some(Operation::Replace { target, value });
            }
        }

        if input == "oct" {
            return Some(Operation::Octal);
        }

        if input == "bksp" {
            return Some(Operation::Back);
        }

        if let Ok(value) = input.parse() {
            return Some(Operation::Insert(value));
        }

        None
    }
}
