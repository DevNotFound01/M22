// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMarkBlockPacket : IMessage<GCMarkBlockPacket>
    {
        private static readonly MessageParser<GCMarkBlockPacket> _parser = new MessageParser<GCMarkBlockPacket>(() => new GCMarkBlockPacket());
        
        public static MessageParser<GCMarkBlockPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMarkBlockPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint image_index_;
        public uint ImageIndex
        {
            get { return image_index_; }
            set { image_index_ = value; }
        }

        private uint block_count_;
        public uint BlockCount
        {
            get { return block_count_; }
            set { block_count_ = value; }
        }

        private Google.Protobuf.ByteString image_;
        public Google.Protobuf.ByteString Image
        {
            get { return image_; }
            set { image_ = value; }
        }

        public GCMarkBlockPacket Clone() { return new GCMarkBlockPacket(this); }

        public GCMarkBlockPacket(GCMarkBlockPacket other) : this()
        {
            image_index_ = other.image_index_;
            block_count_ = other.block_count_;
            image_ = other.image_;
        }

        public override bool Equals(object other) { return Equals(other as GCMarkBlockPacket); }
        
        public bool Equals(GCMarkBlockPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMarkBlockPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
