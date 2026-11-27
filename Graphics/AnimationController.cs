namespace MonogameLibrary.Graphics
{
    public class AnimationController
    {
        #region Members

        private readonly Animation _animation;
        private int _playDirection;
        private int _remainingFrames;
        private TimeSpan _elapsedTime = TimeSpan.Zero;


        public float PlaySpeed { get; set; }
        public bool IsPlaying { get; set; }
        public bool IsPaused { get; set; }
        public bool IsPingPong { get; set; }
        public bool IsLooping { get; set; }
        public bool IsReversed
        {
            get { return _playDirection == -1; }

            set { _playDirection = value ? -1 : 1; }
        }
        public int CurrentFrameIndex { get; set; }
        public AnimationFrame CurrentFrame => _animation.Frames[CurrentFrameIndex];
        public int TotalNumOfFrames => _animation.Frames.Count - 1;

        #endregion Members




        #region Init

        /// <summary>
        /// Create a new animation controller
        /// </summary>
        /// <param name="anim">Animation to control</param>
        public AnimationController(Animation anim)
        {
            _animation = anim;
            IsReversed = _animation.IsReversed;
            IsPingPong = _animation.IsPingPong;
            IsLooping = _animation.IsLooping;

            PlaySpeed = 1.0f;
            _playDirection = IsReversed ? -1 : 1;

            // A ping pong animation has double the number of frames to display than a standard animation
            _remainingFrames = IsPingPong ? TotalNumOfFrames * 2 : TotalNumOfFrames;

            // Start playing by default
            Play();
        }

        #endregion Init





        #region Update

        /// <summary>
        /// Update the animation
        /// </summary>
        /// <param name="gameTime">Game time state info</param>
        public void Update(GameTime gameTime)
        {
            if (!IsPlaying || IsPaused) { return; }

            _elapsedTime += gameTime.ElapsedGameTime;

            if (_elapsedTime * PlaySpeed >= CurrentFrame.Duration)
            {
                _elapsedTime -= CurrentFrame.Duration / PlaySpeed;

                if (!UpdateCurrentFrame())
                {
                    Stop();
                }
            }
        }


        /// <summary>
        /// Change to the next frame in the animation
        /// </summary>
        public bool UpdateCurrentFrame()
        {
            int nextIndex = CurrentFrameIndex + _playDirection;
            bool reachedEnd = nextIndex < 0 || nextIndex > TotalNumOfFrames;

            if (reachedEnd)
            {
                if (IsLooping)
                {
                    if (IsPingPong)
                    {
                        // Reverse play direction
                        _playDirection = -_playDirection;
                        CurrentFrameIndex += _playDirection;
                    }
                    else
                    {
                        // Reset current frame to starting frame
                        CurrentFrameIndex = IsReversed ? TotalNumOfFrames : 0;
                    }
                }
                else
                {
                    _remainingFrames--;

                    // If all frames have been shown end the animation
                    if (_remainingFrames <= 0)
                    {
                        return false;
                    }

                    _playDirection = -_playDirection;
                    CurrentFrameIndex += _playDirection;
                }
            }
            else
            {
                _remainingFrames--;
                CurrentFrameIndex += _playDirection;
            }

            return true;
        }

        #endregion Update






        #region Utility

        public void PlayOnce()
        {
            IsLooping = false;

            int startFrameIndex = IsReversed ? TotalNumOfFrames : 0;
            Play(startFrameIndex);
        }


        /// <summary>
        /// Start playing animation from first frame
        /// </summary>
        public void Play()
        {
            int startFrameIndex = IsReversed ? TotalNumOfFrames : 0;
            Play(startFrameIndex);
        }


        /// <summary>
        /// Start playing animation from specified frame
        /// </summary>
        /// <param name="startFrameIndex"></param>
        public void Play(int startFrameIndex)
        {
            if (startFrameIndex < 0 || startFrameIndex > TotalNumOfFrames)
            {
                throw new ArgumentOutOfRangeException();
            }

            // Don't try to play again if already playing
            if (IsPlaying) { return; }

            CurrentFrameIndex = startFrameIndex;
            IsPlaying = true;
        }


        /// <summary>
        /// Start the animation from a random frame
        /// </summary>
        /// <remarks>
        /// Can be used to stop multiple animations from starting on the same frame and appearing sychronised
        /// </remarks>
        public void PlayRandom()
        {
            Random rand = new Random();
            int randomIndex = rand.Next(0, TotalNumOfFrames);

            Play(randomIndex);
        }


        /// <summary>
        /// Pause the animation
        /// </summary>
        public void Pause()
        {
            if (!IsPlaying || IsPaused) { return; }
            IsPaused = true;
        }


        /// <summary>
        /// Resume the animation
        /// </summary>
        public void UnPause()
        {
            if (IsPlaying && !IsPaused) { return; }
            IsPaused = false;
        }


        /// <summary>
        /// Stop playing animation
        /// </summary>
        public void Stop()
        {
            if (!IsPlaying) { return; }
            IsPlaying = false;
        }


        public void Reset()
        {
            IsReversed = _animation.IsReversed;
            IsPingPong = _animation.IsPingPong;
            IsLooping = _animation.IsLooping;
            IsPingPong = false;
            PlaySpeed = 1.0f;
            CurrentFrameIndex = IsReversed ? TotalNumOfFrames : 0;
            _remainingFrames = IsPingPong ? TotalNumOfFrames * 2 : TotalNumOfFrames;
        }

        #endregion Utility
    }
}
