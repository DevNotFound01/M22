// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTargetPacket : IMessage<GCTargetPacket>
    {
        private static readonly MessageParser<GCTargetPacket> _parser = new MessageParser<GCTargetPacket>(() => new GCTargetPacket());
        
        public static MessageParser<GCTargetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTargetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private int cur_hp_;
        public int CurHp
        {
            get { return cur_hp_; }
            set { cur_hp_ = value; }
        }

        private int max_hp_;
        public int MaxHp
        {
            get { return max_hp_; }
            set { max_hp_ = value; }
        }

        private uint hppercent_;
        public uint Hppercent
        {
            get { return hppercent_; }
            set { hppercent_ = value; }
        }

        private uint element_;
        public uint Element
        {
            get { return element_; }
            set { element_ = value; }
        }

        public GCTargetPacket Clone() { return new GCTargetPacket(this); }

        public GCTargetPacket(GCTargetPacket other) : this()
        {
            vid_ = other.vid_;
            cur_hp_ = other.cur_hp_;
            max_hp_ = other.max_hp_;
            hppercent_ = other.hppercent_;
            element_ = other.element_;
        }

        public override bool Equals(object other) { return Equals(other as GCTargetPacket); }
        
        public bool Equals(GCTargetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTargetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
