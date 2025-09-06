namespace Core.Chunks
{
    public class GeneratedChunk
    {
        public ChunkCoordinates coords;
        public byte[] voxelData;

        public GeneratedChunk(ChunkCoordinates coords, byte[] data)
        {
            this.coords = coords;
            this.voxelData = data;
        }
    }
}