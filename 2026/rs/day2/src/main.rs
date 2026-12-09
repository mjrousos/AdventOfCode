use std::{error::Error, fs};

struct Robot {
    current_waypoint: u8,
}

const START_WAYPOINT: u8 = 6; // r

impl Robot {
    fn new() -> Self {
        Self::starting_at(START_WAYPOINT)
    }

    fn starting_at(start: u8) -> Self {
        Self {
            current_waypoint: start,
        }
    }

    fn move_to_waypoint(&mut self, target_waypoint: u8) -> u8 {
        let distance = if target_waypoint > self.current_waypoint {
            target_waypoint - self.current_waypoint
        } else {
            target_waypoint + 6 - self.current_waypoint
        };
        self.current_waypoint = target_waypoint;

        distance
    }
}

impl Default for Robot {
    fn default() -> Self {
        Self::new()
    }
}

fn main() -> Result<(), Box<dyn Error>> {
    let instructions = fs::read_to_string("input.txt")?
        .trim()
        .chars()
        .map(|c| match c {
            'r' => 6,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => panic!("Invalid waypoint character"),
        })
        .collect::<Vec<u8>>();

    let mut robot = Robot::new();
    let mut total_distance: u32 = 0;

    for &target_waypoint in &instructions {
        total_distance += u32::from(robot.move_to_waypoint(target_waypoint));
    }

    println!("Total distance: {total_distance}");

    let mut instructions = instructions;
    instructions.sort_by(|a, b| b.cmp(a));

    let mut robot = Robot::new();
    let mut total_distance: u32 = 0;

    for &target_waypoint in &instructions {
        total_distance += u32::from(robot.move_to_waypoint(target_waypoint));
    }

    println!("Total sorted distance: {total_distance}");

    Ok(())
}
