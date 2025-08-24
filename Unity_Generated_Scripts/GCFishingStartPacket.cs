// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCFishingStartPacket : IMessage<GCFishingStartPacket>
    {
        private static readonly MessageParser<GCFishingStartPacket> _parser = new MessageParser<GCFishingStartPacket>(() => new GCFishingStartPacket());
        
        public static MessageParser<GCFishingStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCFishingStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint dir_;
        public uint Dir
        {
            get { return dir_; }
            set { dir_ = value; }
        }

        public GCFishingStartPacket Clone() { return new GCFishingStartPacket(this); }

        public GCFishingStartPacket(GCFishingStartPacket other) : this()
        {
            vid_ = other.vid_;
            dir_ = other.dir_;
        }

        public override bool Equals(object other) { return Equals(other as GCFishingStartPacket); }
        
        public bool Equals(GCFishingStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCFishingStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
