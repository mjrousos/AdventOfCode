use std::{cmp, error::Error, fs};

fn get_character_value(c: char) -> Result<u8, char> {
    match c {
        '?' => Ok(0),
        'r' => Ok(1),
        'o' => Ok(2),
        'y' => Ok(3),
        'g' => Ok(4),
        'b' => Ok(5),
        'v' => Ok(6),
        _ => Err(c)
    }
}

fn check_key(key: &mut [u8], pattern: &[u8]) -> bool {
    for i in 0..cmp::min(key.len(), pattern.len()) {
        if key[i] != pattern[i] && pattern[i] != 0 {
            if key[i] == 0 {
                key[i] = pattern[i];
            } else {
                return false;
            }
        }
    }

    return true;
}

fn find_shortest_key(input: &[u8]) -> usize {
    let mut key = vec![0; 0];
    let mut solution_found = false;

    while key.len() <= input.len() {
        key = vec![0; key.len() + 1];
        solution_found = true;
        
        let mut i = 0;
        while i < input.len() {
            if !check_key(&mut key, &input[i..]) {
                solution_found = false;
                break;
            }
            i += key.len();
        }

        if solution_found {
            break;
        }
    }

    if !solution_found {
        panic!("No solution found for input {:?}", input);
    }

    return key.len();
}

// Alternate implementation of find_shortest_key using iterator methods
fn find_shortest_key_alternate(input: &[u8]) -> usize {
    (1..=input.len()).find(|&len| {
        let mut key = vec![0; len];
        input.chunks(len).all(|block| check_key(&mut key, block))
    }).unwrap_or_else(|| panic!("No solution found for input {:?}", input))
}

fn main() -> Result<(), Box<dyn Error>> {
    let input_str = fs::read_to_string("input.txt")?
        .lines()
        .map(|line| 
            line.chars().map(|c| 
                get_character_value(c).map_err(|c| format!("Unexpected character: {}", c)))
            .collect::<Result<Vec<u8>, _>>())
        .collect::<Result<Vec<Vec<u8>>, _>>()?;

    let mut total_key_length = 0;
    for line in input_str {
        println!("{:?}", line);
        let shortest_key_length = find_shortest_key(&line);
        println!("Shortest key length: {}", shortest_key_length);
        total_key_length += shortest_key_length;
    }
    println!("Total key length: {}", total_key_length);

    let input_str = fs::read_to_string("input.txt")?
        .replace("\n", "")
        .replace("\r", "")
        .chars()
        .map(|c| get_character_value(c).map_err(|c| format!("Unexpected character: {}", c)))
        .collect::<Result<Vec<u8>, _>>()?;

    let shortest_key_length = find_shortest_key(&input_str);
    println!("Shortest key length for entire input: {}", shortest_key_length);

    Ok(())
}
