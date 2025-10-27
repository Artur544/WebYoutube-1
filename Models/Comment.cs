namespace trabYoutube.Model
{
    public record class Comment
    {
        private uint _likes = 0;
        private uint _dislikes = 0;

        public Guid Id
        {
            get; set;
        }

        public string? Description
        {
            get; set;
        }
        
        //likes
        public uint Likes
        {
            get
            {
                return _likes;
            }
        }

        public void Like()
        {
            _likes++;
        }

        //dislikes
        public uint Dislikes
        {
            get
            {
                return _dislikes;
            }
        }

        public void Dislike()
        {
            _dislikes++;
        }
    }
}